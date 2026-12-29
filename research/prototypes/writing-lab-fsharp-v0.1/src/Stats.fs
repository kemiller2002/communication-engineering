/// Pure, deterministic statistics. No clock, no ambient randomness.
module WritingLab.Stats

open System

/// Stable 64-bit hash (FNV-1a), used for seeds and for order assignment so that a rerun reproduces every choice.
let stableHash (text: string) : uint64 =
    text
    |> Text.Encoding.UTF8.GetBytes
    |> Array.fold (fun h b -> (h ^^^ uint64 b) * 1099511628211UL) 14695981039346656037UL

/// True when item `key` should be shown in swapped order.
let swapFor (key: string) = (stableHash ("order:" + key) >>> 17) % 2UL = 1UL

/// Deterministic shuffle: sort by hash of seed plus key.
let shuffleBy (seed: string) (key: 'a -> string) (items: 'a list) =
    items |> List.sortBy (fun x -> stableHash (seed + "|" + key x))

let private logFactorial n = Seq.init n (fun i -> log (float (i + 1))) |> Seq.sum

let binomialPmf n k (p: float) =
    if p <= 0.0 then (if k = 0 then 1.0 else 0.0)
    elif p >= 1.0 then (if k = n then 1.0 else 0.0)
    else exp (logFactorial n - logFactorial k - logFactorial (n - k) + float k * log p + float (n - k) * log (1.0 - p))

/// Exact two-sided sign test against p = 0.5.
let signTest wins losses =
    let n = wins + losses
    if n = 0 then 1.0
    else
        let extreme = max wins losses
        let tail = Seq.init (n - extreme + 1) (fun i -> binomialPmf n (extreme + i) 0.5) |> Seq.sum
        min 1.0 (2.0 * tail)

/// Wilson 95% interval for a proportion.
let wilson successes n =
    if n = 0 then (nan, nan)
    else
        let z = 1.959964
        let nf, p = float n, float successes / float n
        let d = 1.0 + z * z / nf
        let c = p + z * z / (2.0 * nf)
        let h = z * sqrt (p * (1.0 - p) / nf + z * z / (4.0 * nf * nf))
        ((c - h) / d, (c + h) / d)

let mean (xs: float list) = if List.isEmpty xs then nan else List.average xs

/// Percentile bootstrap over clusters. Each cluster contributes its own mean, so repeated judgments of one text
/// are not counted as independent observations.
let clusterBootstrap (seed: string) (iterations: int) (clusters: float list list) =
    let means = clusters |> List.filter (List.isEmpty >> not) |> List.map List.average |> List.toArray
    if means.Length = 0 then (nan, nan, nan)
    else
        let rng = Random(int (stableHash seed % 2147483647UL))
        let draws =
            Array.init iterations (fun _ ->
                Array.init means.Length (fun _ -> means[rng.Next means.Length]) |> Array.average)
            |> Array.sort
        let at q = draws[min (iterations - 1) (int (q * float iterations))]
        (Array.average means, at 0.025, at 0.975)

/// Exact sign-flip permutation test on cluster means (two-sided) when there are 16 clusters or fewer.
let signFlipTest (clusterMeans: float list) =
    let xs = List.toArray clusterMeans
    let n = xs.Length
    if n = 0 || n > 16 then nan
    else
        let observed = abs (Array.sum xs)
        let total = 1 <<< n
        let hits =
            Seq.init total (fun mask -> xs |> Array.mapi (fun i x -> if (mask >>> i) &&& 1 = 1 then -x else x) |> Array.sum |> abs)
            |> Seq.filter (fun s -> s >= observed - 1e-12)
            |> Seq.length
        float hits / float total
