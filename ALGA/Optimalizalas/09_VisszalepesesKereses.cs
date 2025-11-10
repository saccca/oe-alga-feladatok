using System;
using System.Reflection.Emit;

namespace OE.ALGA.Optimalizalas
{
    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;                                                //részproblémák, szintek száma
        protected int[] M;                                              //lehetséges részmegoldások száma, M[szint] szint-en elérhető részmegoldások száma
        protected T[,] R;                                             //M[szint, i] szint. szint i. részmegoldás
        protected Func<int, T, bool> ft;                                       
        protected Func<int, T, T[], bool> fk;
        protected Func<T[], float> josag;

        public int LepesSzam { get; private set; }

        public VisszalepesesOptimalizacio(int n, int[] m, T[,] r, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], float> josag)
        {
            this.n = n;
            M = m;
            R = r;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;   
        }


        public virtual void Backtrack(int szint, ref T[] E, ref bool van, ref T[] O)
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
                                Array.Copy(E,O,E.Length);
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

    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;

        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
            
        }

        public int LepesSzam { get; private set; }

        public bool[] OptimalisMegoldas()
        {
            int n = problema.n;
            int[] M = new int[n];
            bool[,] R = new bool[n, 2];  //tömbök létrehozása

            for (int i = 0; i < n; i++)
            {
                M[i] = 2;       //M mindig 2 
                R[i, 0] = true;
                R[i, 1] = false;
                
            }

            var opt = new VisszalepesesOptimalizacio<bool>(n, M, R, (szint, elem) => true, fk, josag);

            var optmegoldas = opt.OptimalisMegoldas();
            this.LepesSzam = opt.LepesSzam;
            return optmegoldas;

        }

        public float josag(bool[] pakolas)
        {
            return problema.OsszErtek(pakolas);
        }

        public bool fk(int szint, bool R, bool[] E)
        {
            E[szint] = R;
            return problema.OsszSuly(E) <= problema.Wmax;
        }

        public float OptimalisErtek()
        {
            var optmegoldas = OptimalisMegoldas();
            return problema.OsszErtek(optmegoldas);
        }
          
    }

    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        protected Func<int, T[], float> fb;
        public int LepesSzam { get; set; }
        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] m, T[,] r, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], float> josag, Func<int, T[], float> fb) : base(n, m, r, ft, fk, josag)
        {
            
            this.fb = fb;
        }

        
        public override void Backtrack(int szint, ref T[] E, ref bool van, ref T[] O)
        {
            var i = -1;
            while (i < M[szint] - 1)
            {
                i++;
                LepesSzam++;
                if (ft(szint, R[szint, i]))
                {
                    if (fk(szint, R[szint, i], E))
                    {
                        E[szint] = R[szint, i];
                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(O))
                            {
                                Array.Copy(E, O, E.Length);
                            }
                            van = true;
                        }
                        else
                        {
                            if (josag(E) + fb(szint, E) > josag(O))
                            {
                                Backtrack(szint + 1, ref E, ref van, ref O);
                            }
                        }
                    }
                }
            }
        }  
    }

    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    { 
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }
        public int LepesSzam { get; private set; }


        public bool[] OptimalisMegoldas()
        {
            int n = problema.n;
            int[] M = new int[n];
            bool[,] R = new bool[n, 2];  //tömbök létrehozása

            for (int i = 0; i < n; i++)
            {
                M[i] = 2;       //M mindig 2 
                R[i, 0] = true;
                R[i, 1] = false;

            }

            var opt = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(n, M, R, (szint, elem) => true, fk, josag, fb);

            var optmegoldas = opt.OptimalisMegoldas();
            this.LepesSzam = opt.LepesSzam;
            return optmegoldas;

        }

        private float fb(int szint, bool[] E)
        {
            var b = 0;
            for (int i = szint; i < problema.n; i++)
            {
                if (problema.OsszSuly(E) + problema.w[i] <= problema.Wmax)
                {
                    b = (int)(b + problema.p[i]);
                }
                LepesSzam++;
            }
            return b;
        }

        public float OptimalisErtek()
        {
            var optmegoldas = OptimalisMegoldas();
            return problema.OsszErtek(optmegoldas);
        }
    }
}
