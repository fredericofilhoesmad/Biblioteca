class Program
{
    static void Main(string[] args)
    {
        string caminho = "biblioteca.txt";
        string boasvindas = "Benvindo a biblioteca\n";





        File.WriteAllText(caminho, boasvindas); 
        File.AppendAllText(caminho, "procure por livros");
        




        
        using (StreamReader reader = new StreamReader(caminho))
        {
            string? linha;
            while ((linha = reader.ReadLine()) != null)
            {
                Console.WriteLine(linha);
            }
        }











    }
}
