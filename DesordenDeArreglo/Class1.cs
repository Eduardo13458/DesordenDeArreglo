using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DesordenDeArreglo
{
    internal class VectorManager
    {
        const int DEFAULT_SIZE = 10;
        private int[] vector;
        public int[] Vector
        { get { return vector; } }

        public VectorManager(int size)
        {
            vector = new int[size];

        }

        public VectorManager()
        {
            vector = new int[DEFAULT_SIZE];

        }

        public void Fill() 
        { 
        for (int i = 0; i < vector.Length; i++)
            {
                vector[i] = i + 1;
            }
        }

        public void Shuffle()
        {
            Random random = new Random();
            for (int i = vector.Length - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);
                int temp = vector[i];
                vector[i] = vector[j];
                vector[j] = temp;
                
            }

        }
    
    
    }
}
