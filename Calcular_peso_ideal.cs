    class Program
    {
        static void Main(string[] args)
        {
            string h; //Cria uma váriavel do tipo string | Creates a string variable
            string sexo; //Cria uma váriavel do tipo string | Creates a string variable

            Console.WriteLine("Digite o seu sexo (digite 1 para homem, digite 2 para mulher)"); //Digita no console "Digite o seu sexo (digite 1 para homem, digite 2 para mulher)" | Type in the console "Digite o seu sexo (digite 1 para homem, digite 2 para mulher)"
            sexo = Console.ReadLine(); //Armazena o input do usuário na váriavel "sexo" | Stores user input in the "sexo" variable

            Console.WriteLine("Digite a sua altura"); //Digita no console "Digite a sua altura" | Type in the console "Digite a sua altura"
            h = Console.ReadLine(); //Armazena o input do usuário na váriavel "h" | Stores user input in the "h" variable

            if (int.Parse(sexo) == 1) //Checa se a váriavel "sexo" transformada para int (inteiro) for igual a 1 | Checks if the variable "sexo" transformed to int (integer) is equal to 1
            {
                Console.WriteLine($"O peso ideal para você é: {float.Parse("72,7") * float.Parse(h) - 58}"); //Digita no console "O peso ideal para você é:" e transforma os valores em float e faz a conta usando uma fórmula especifica e digita no console | Type in the console "O pesoa ideal para você é:" and transform the values into float and do the calculation using a specific formula and type in the console
            }
            else //Se a váriavel "sexo" transformamada pra int(inteiro) não for igual a 1 | If the variable "sexo" transformed to int (integer) is not equal to 1
            {
                Console.WriteLine($"O peso ideal para você é: {float.Parse("62,1") * float.Parse(h) - float.Parse("44,7")} Kg"); //Digita no console "O peso ideal para você é:" e transforma os valores em float e faz a conta usando uma fórmula especifica e digita no console | Type in the console "O pesoa ideal para você é:" and transform the values into float and do the calculation using a specific formula and type in the console
            }
        }
    }
