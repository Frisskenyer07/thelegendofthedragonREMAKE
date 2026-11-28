using System;
using System.Collections.Generic;
using System.Text;

namespace tlotdREMAKEEEEEEE
{
    internal class Quiz
    {
        public Quiz(int id, string kvescson, string kvescsonvalasz, string dicseret, string lebaszas, int discountmennyiseg)
        {
            Id = id;
            Kvescson = kvescson;
            Kvescsonvalasz = kvescsonvalasz;
            Dicseret = dicseret;
            Lebaszas = lebaszas;
            Discountmennyiseg = discountmennyiseg;
        }

        public int Id { get; private set; }
        public string Kvescson { get; private set; }
        public string Kvescsonvalasz { get; private set; }
        public string Dicseret { get; private set; }
        public string Lebaszas { get; private set; }
        public int Discountmennyiseg { get; private set; }
    }
}
