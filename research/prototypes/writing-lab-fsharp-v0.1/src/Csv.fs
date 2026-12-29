/// RFC 4180 reader as a fold over characters.
module WritingLab.Csv

type private State = { Rows: string list list; Row: string list; Cell: System.Text.StringBuilder; Quoted: bool; PendingQuote: bool }

let parse (text: string) : string list list =
    let start = { Rows = []; Row = []; Cell = System.Text.StringBuilder(); Quoted = false; PendingQuote = false }
    let endCell s = { s with Row = s.Cell.ToString() :: s.Row; Cell = System.Text.StringBuilder() }
    let endRow s = let s = endCell s in { s with Rows = List.rev s.Row :: s.Rows; Row = [] }
    let rec step s c =
        if s.PendingQuote then
            if c = '"' then { s with Cell = s.Cell.Append '"'; PendingQuote = false }
            else step { s with PendingQuote = false; Quoted = false } c
        elif s.Quoted then
            if c = '"' then { s with PendingQuote = true } else { s with Cell = s.Cell.Append c }
        else
            match c with
            | '"' -> { s with Quoted = true }
            | ',' -> endCell s
            | '\n' -> endRow s
            | '\r' -> s
            | _ -> { s with Cell = s.Cell.Append c }
    let final = text |> Seq.fold step start
    let final = if final.Cell.Length > 0 || not final.Row.IsEmpty then endRow final else final
    List.rev final.Rows
