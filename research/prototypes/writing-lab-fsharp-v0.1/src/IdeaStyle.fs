/// EX-W3: is a stronger idea or a stronger style worth more to the reader? Idea and final edit are crossed.
module WritingLab.IdeaStyle

open System.IO

type Topic = { Id: string; Reader: string; Evidence: string }

let load (path: string) =
    File.ReadAllText path |> Json.tryParse |> Option.map Json.items |> Option.defaultValue []
    |> List.map (fun t ->
        let findings = Json.field "findings" t |> Option.map Json.items |> Option.defaultValue []
        { Id = Json.stringField "id" t
          Reader = Json.stringField "reader" t
          Evidence =
            findings
            |> List.mapi (fun i f ->
                let g name = Json.stringField name f
                $"{i + 1}. " + g "finding" + "\n   Data: " + g "data" + "\n   Limits: " + g "limits")
            |> String.concat "\n" })

let private material (t: Topic) = $"Reader: {t.Reader}\n\nEvidence:\n{t.Evidence}"

let mainPoint t =
    $"{material t}\n\nState the main point that a short article for this reader should make from this evidence. Return only the point, in one or two sentences."

let foundPoint t =
    $"{material t}\n\nFind a point worth a short article for this reader. Work through these steps privately.\n"
    + "1. Which two findings disagree, or look as if they do? Which would surprise the people who ran the study? What did everyone measure, and what did nobody measure?\n"
    + "2. From those, write three candidate points, each starting from a different part of the evidence.\n"
    + "3. For each, suppose the evidence had come out the other way. Discard a point you would have written anyway.\n"
    + "4. Discard a point the evidence does not support at the strength stated, and one this reader would already say.\n"
    + "5. Of what is left, keep the one that would most change what this reader does next.\n"
    + "Return only the chosen point, in one or two plain sentences."

let article t point =
    $"{material t}\n\nWrite a short article for this reader, 250 to 350 words. Its point: {point}\nUse only the evidence supplied."

let copyedit draft =
    $"Correct any errors of grammar, spelling, punctuation or consistency in this article. Change nothing else. Return only the article.\n\n{draft}"

let styleEdit draft =
    "Edit this article for eloquence. Give it rhythm that follows the thought, exact verbs, sentences that end on the word that matters, and one image or turn of phrase that a reader would remember because it carries the argument. "
    + "Remove filler and cliche. Keep the point, every fact, every limit and roughly the same length. Return only the article.\n\n" + draft

let readerQuestion (t: Topic) =
    $"Reader: {t.Reader}\n\nThis reader has five minutes. Judge as that reader would. Which of these two articles would they be more glad to have read?"

let pointQuestion (t: Topic) =
    $"Reader: {t.Reader}\n\nEach text is the main point of a possible article for this reader. Which point is more worth this reader's attention: true to what it says it rests on, not already obvious to them, and likely to change what they do?"

let checkPrompt (t: Topic) text =
    $"<evidence>\n{t.Evidence}\n</evidence>\n\n<text>\n{text}\n</text>\n\nList short quotes from the text that state something factual which the evidence does not support, or state it more strongly than the evidence allows. Opinions, advice and plainly marked inferences do not count. Return only JSON: {{\"distorted\": [], \"unsupported\": [\"quote\"], \"omittedLimits\": []}}"
