using System;

namespace OE.ALGA.Optimalizalas
{
    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;                                                //részproblémák, szintek száma
        protected int[] M;                                              //lehetséges részmegoldások száma, M[szint] szint-en elérhető részmegoldások száma
        protected T[,] R;                                             //M[szint, i] szint. szint i. részmegoldás
        protected Func<int, T, bool> ft;                                //       
        protected Func<int, T, T[], bool> fk;
        protected Func<T[], int> josag;

        public int LepesSzam { get; private set; }

        public VisszalepesesOptimalizacio(int n, int[] m, T[,] r, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], int> josag)
        {
            this.n = n;
            M = m;
            R = r;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
            LepesSzam = 0;
        }

        

        protected void Backtrack(int szint, ref T[] E, ref bool van, ref T[] O)
        {
            var i = -1;
            while (i < M[szint]-1)
            {
                i++;
                LepesSzam++;
                if (ft(szint, R[szint, i]))
                {
                    if (fk(szint, R[szint,i],E))
                    {
                        E[szint] = R[szint, i];
                        if (szint == n-1)
                        {
                            if (!van || josag(E) > josag(O))
                            {
                                O = E;
                            }
                            van = true;
                        }
                        else
                        {
                            Backtrack(szint + 1, ref E, ref van, ref O);
                        }
                    }
                }
            }
        }

        public T[] OptimalisMegoldas()
        {
            T[] E = new T[n];
            T[] O = new T[n];
            bool van = false;
            Backtrack(0, ref E, ref van, ref O);
            return O;
        }
    }

    public class VisszalépésesHátizsákPakolás
    {
        protected HatizsakProblema problema;

        public VisszalépésesHátizsákPakolás(HatizsakProblema problema)
        {
            this.problema = problema;
            LepesSzam = 0;
        }

        public int LepesSzam { get; private set; }

        

    }

}
