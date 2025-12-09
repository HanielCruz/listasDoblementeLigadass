namespace listasDoblementeLigadass
{
    internal class Program
    {
        public static void Main()
        {
            listas lista = new listas();

            lista.InsertarInicio(3);
            lista.InsertarInicio(2);
            lista.InsertarInicio(1);

            lista.InsertarFinal(4);
            lista.InsertarFinal(5);

            Console.WriteLine("Recorrido normal:");
            lista.imprimir();

            Console.WriteLine("Recorrido inverso:");
            lista.imprimirReversa();

            lista.eliminar(3);

            Console.WriteLine("Después de eliminar el 3:");
            lista.imprimir();
        }
    }
}
