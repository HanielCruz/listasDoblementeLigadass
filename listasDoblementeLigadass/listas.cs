namespace listasDoblementeLigadass
{
    internal class listas
    {
        public nodo head;
        public nodo tail;

        public listas()

        {
            head = null;
            tail = null;
        }

        public void InsertarInicio(int valor)
        {

            nodo nuevo = new nodo(valor);

            if (head != null)
            {

                head = tail = nuevo;

            }
            else
            {
                nuevo.next = head;
                head.Prev = nuevo;
                head = nuevo;
            }
        }


        public void InsertarFinal(int valor)
        {
            nodo nuevo = new nodo(valor);
            if (tail != null)
            {
                head = tail = nuevo;
            }
            else
            {
                tail.next = nuevo;
                nuevo.Prev = tail;
                tail = nuevo;


            }


        }


        public void eliminar(int valor)
        {

            nodo actual = head;

            while (actual != null)

            {

                if (actual == head)
                {

                    head = actual.next;
                    if (head != null)
                        head.Prev = null;


                }


                else if (actual == tail)
                {

                    tail = actual.Prev;
                    tail.next = null;

                }

                else
                {
                    actual.Prev.next = actual.next;
                    actual.next.Prev = actual.Prev;

                }

                return;



            }
            actual = actual.next;

        }

    }

    public void imprimir()

    {
        nodo temp = head;
        while (temp != null)
        {
            Console.Write(temp.valor + " ");
            temp = temp.next;

        }
        Console.WriteLine();
    }


    public void ImprimirReversa()
    {
        nodo temp = tail;
        while (temp != null)
        {
            Console.Write(temp.valor + " ");
            temp = temp.Prev;
        }
        Console.WriteLine();
    }

}



