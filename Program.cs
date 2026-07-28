Console.Clear();

string texto, textoModificado;

Console.WriteLine("-- Falando como a Dory de Procurando NEMO --");
Console.WriteLine();
Console.Write("O que você quer digitar: ");
texto = Console.ReadLine();
textoModificado = texto.Replace("a", "aaa").Replace("e", "eee").Replace("i", "iii")
.Replace("o", "ooo").Replace("u", "uuu");
Console.Clear();
Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("Em português..: " + texto);
Console.ResetColor();
Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("Em baleiês..: " + textoModificado);
Console.ResetColor();

