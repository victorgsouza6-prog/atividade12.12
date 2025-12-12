 
 ////1
 int numero;
        int soma = 0;

        do
        {
            Console.Write("Digite um número (0 para encerrar): ");
            numero = int.Parse(Console.ReadLine());
            soma += numero;

        } while (numero != 0);

        Console.WriteLine("A soma dos números digitados é: " + soma); 

        string senha = "";

         while (senha != "1234")
        {
            Console.Write("Digite a senha: ");
            senha = Console.ReadLine();
        }

        Console.WriteLine("Senha correta. Acesso liberado!");
    
   int i = 50;

        while (i >= 0)
        {
            Console.WriteLine(i);
            i--;
        } 

 /////2
 bool repetir = true;

        while (repetir)
        {
            Console.Write("Quantos alunos existem na turma? ");
            int quantidade = int.Parse(Console.ReadLine());

            double[] notas = new double[quantidade];

            for (int i = 0; i < quantidade; i++)
            {
                double nota;
                do
                {
                    Console.Write($"Digite a nota do aluno {i + 1} (0 a 10): ");
                    nota = double.Parse(Console.ReadLine());
                }
                while (nota < 0 || nota > 10); // OPCIONAL: validação

                notas[i] = nota;
            }

            Console.WriteLine("\nNotas digitadas:");
            foreach (double n in notas)
            {
                Console.Write(n + " ");
            }
            Console.WriteLine();

            double maior = notas[0];
            double menor = notas[0];
            double soma = 0;

            foreach (double n in notas)
            {
                if (n > maior) maior = n;
                if (n < menor) menor = n;
                soma += n;
            }

            double media = soma / quantidade;

            int acimaMedia = 0;
            foreach (double n in notas)
            {
                if (n > media)
                    acimaMedia++;
            }

            double[] notasOrdenadas = (double[])notas.Clone();
            Array.Sort(notasOrdenadas);

            Console.WriteLine("\n===== RESULTADOS =====");
            Console.WriteLine($"Maior nota: {maior}");
            Console.WriteLine($"Menor nota: {menor}");
            Console.WriteLine($"Média da turma: {media:F2}");
            Console.WriteLine($"Alunos acima da média: {acimaMedia}");

            Console.WriteLine("Notas ordenadas (menor → maior):");
            foreach (double n in notasOrdenadas)
            {
                Console.Write(n + " ");
            }

            Console.WriteLine("\n\nDeseja cadastrar outra turma? (S/N)");
            string opc = Console.ReadLine().ToUpper();

            if (opc != "S")
                repetir = false;

            Console.WriteLine();
        }

        Console.WriteLine("Programa encerrado!"); 

        ///3
    