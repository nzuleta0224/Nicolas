open App
open System

[<EntryPoint>]
let main _ =
    Console.OutputEncoding <- System.Text.Encoding.UTF8
    Console.InputEncoding <- System.Text.Encoding.UTF8
    Console.Clear()
    Enrutador.mostrar()
    0