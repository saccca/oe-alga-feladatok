using System;

namespace OE.ALGA.Optimalizalas
{
    public class HatizsakProblema
    {
        public int n { get; }  //hátizsákba pakolható tárgyak száma
        public int Wmax { get; } //hátizsák mérete
        public int[] w; //egyes tárgyak súlyai
        public float[] p; // egyes tárgyak értékei

        public HatizsakProblema(int n, int wmax, int[] w, float[] p)
        {
            this.n = n;
            Wmax = wmax;
            this.w = w;
            this.p = p;
        }

        public float OsszSuly(bool[]X)
        {
            float s = 0;
            for (int i = 0; i < n; i++)
            {
                if (X[i] == true)
                {
                    s = s + w[i];
                }
            }
            return s;
        }

        public float OsszErtek(bool[]X)
        {
            float s = 0;
            for(int i = 0;i < n; i++)
            {
                if(X[i] == true)
                {
                    s = s + p[i];
                }
            }
            return s;
        }

        public bool Ervenyes(bool[]X)
        {
            if (OsszSuly(X)<=Wmax)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }

    public class NyersEro<T> 
    {
        int m; //lehetséges megoldások száma
        Func<int, T> generator;
        Func<T, float> josag;
        public int LepesSzam { get; private set; }

        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
        }


        public T OptimalisMegoldas()
        {
            T o = generator(1);        
            for (int i = 2; i <= m; i++) 
            {
                T x = generator(i);
                LepesSzam++;
                if (josag(x) > josag(o))
                {
                    o = x;
                }
            }
            return o;
        }

    }

    public class NyersEroHatizsakPakolas
    {
        public int LepesSzam { get; private set; }
        public HatizsakProblema problema;
        float optertek;

        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        public bool[] Generator (int i)
        {
            int szam = i - 1;
            bool[] K = new bool[problema.n];
            for (int j = 0; j < problema.n; j++)
            {
                K[j] = ((szam/(int)Math.Pow(2, j))  % 2) == 1;
            }
            return K;
        }

        public float Josag(bool[] tomb)
        {
            if (problema.Ervenyes(tomb))
            {
                return problema.OsszErtek(tomb);
            }
            return -1;
        }

        public bool[] OptimalisMegoldas()
        {
            int m = ((int)Math.Pow(2, problema.n));
            
            NyersEro<bool[]> obj = new NyersEro<bool[]>(m,Generator,Josag);
            bool[] tomb = obj.OptimalisMegoldas();
            
            LepesSzam = obj.LepesSzam;

            optertek = problema.OsszErtek(tomb);
            
            return tomb;
        }
    
        public float OptimalisErtek()
        {
            if (optertek==0)
            {
                OptimalisMegoldas();
            }
            return optertek;           
        }
    }
}
