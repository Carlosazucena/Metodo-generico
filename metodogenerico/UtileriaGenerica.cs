using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metodogenerico
{
    public static class UtileriaGenerica
    {
        public static T Echo<T>(T valor)
        {
            return valor;

        }

        public static bool Esigual<T>(T primerValor, T SegundoValor)
        {
            return EqualityComparer<T>.Default.Equals(primerValor, SegundoValor);





        }

        public static T Max<T>(T primerValor, T Segundovalor)
            where T : IComparable<T>
        {


            return primerValor.CompareTo(Segundovalor)
                >= 0 ? primerValor : Segundovalor;



        }

        public static List<T> repetir<T>(T valor, int repetir)
        {
            var list = new List<T>();
            for (int i = 0; i < repetir; i++)
                list.Add(valor);
            return list;

        }
    }
}
