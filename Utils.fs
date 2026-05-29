//
// Programa con ejemplo de animaciones para ser usado como base
// del trabajo final de la materia de Programacion I.
//
// El codigo es libre y puede ser modificado.
// Autor: Leonardo Valencia Olarte
// leonardo.valencia@utp.edu.co
//

module App.Utils

open System

let private clamp value minValue maxValue =
    if value < minValue then minValue
    elif value > maxValue then maxValue
    else value

let private safeSetCursorPosition x y =
    let x' = clamp x 0 (Console.BufferWidth - 1)
    let y' = clamp y 0 (Console.BufferHeight - 1)
    Console.SetCursorPosition(x', y')


//
// Funcion simple para mostrar un mensaje en la pantalla
// en las coordenadas (x,y) y con el color especififado.
//
let mostrarMensaje x y color (msg:string) =
    safeSetCursorPosition x y
    Console.ForegroundColor <- color
    msg |> Console.Write
    
let mostrarMensajeDerecha y color (msg:string) =
    let x = max 0 (Console.BufferWidth - msg.Length)
    mostrarMensaje x y color msg

    