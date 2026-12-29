/// Small total helpers over System.Text.Json.
module WritingLab.Json

open System.Text.Json
open System.Text.Json.Nodes

let private options = JsonSerializerOptions(WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping)
let private compact = JsonSerializerOptions(Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping)

let str (s: string) : JsonNode = JsonValue.Create s
let num (x: float) : JsonNode = if System.Double.IsFinite x then JsonValue.Create(System.Math.Round(x, 5)) else null
let int' (x: int) : JsonNode = JsonValue.Create x
let bool' (x: bool) : JsonNode = JsonValue.Create x
let arr (xs: JsonNode seq) : JsonNode = JsonArray(Seq.toArray xs)
let obj' (fields: (string * JsonNode) seq) : JsonNode =
    JsonObject(fields |> Seq.map (fun (k, v) -> System.Collections.Generic.KeyValuePair(k, v)))

let render (node: JsonNode) = node.ToJsonString options
let line (node: JsonNode) = node.ToJsonString compact

let tryParse (text: string) : JsonNode option =
    try JsonNode.Parse text |> Option.ofObj with _ -> None

/// Model replies may wrap JSON in prose or fences; take the outermost object.
let tryParseLoose (text: string) =
    match text.IndexOf '{', text.LastIndexOf '}' with
    | a, b when a >= 0 && b > a -> tryParse (text.Substring(a, b - a + 1))
    | _ -> None

let field (name: string) (node: JsonNode) : JsonNode option =
    match node with
    | :? JsonObject as o when o.ContainsKey name -> Option.ofObj o[name]
    | _ -> None

let asString (node: JsonNode) = try Some(node.GetValue<string>()) with _ -> None
let asFloat (node: JsonNode) = try Some(node.GetValue<float>()) with _ -> None
let asInt (node: JsonNode) = asFloat node |> Option.map int
let asBool (node: JsonNode) = try Some(node.GetValue<bool>()) with _ -> None
let items (node: JsonNode) = match node with :? JsonArray as a -> a |> Seq.toList | _ -> []
let stringField name node = field name node |> Option.bind asString |> Option.defaultValue ""
