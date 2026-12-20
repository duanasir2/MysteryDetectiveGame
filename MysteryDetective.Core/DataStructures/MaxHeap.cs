
using System;
using System.Collections.Generic;

namespace MysteryDetective.Core.DataStructures
{
    public class MaxHeap
    {
        private List<int> heap;

        public MaxHeap()
        {
            heap = new List<int>();
        }

        public int Count
        {
            get { return heap.Count; }
        }

        public void Insert(int value)
        {
            heap.Add(value);

            int current = heap.Count - 1;

            while (current > 0)
            {
                int parent = (current - 1) / 2;

                if (heap[parent] >= heap[current])
                {
                    break;
                }

                int temp = heap[parent];
                heap[parent] = heap[current];
                heap[current] = temp;

                current = parent;
            }
        }

        public int GetMax()
        {
            if (heap.Count == 0)
            {
                throw new InvalidOperationException(
                    "Heap is empty.");
            }

            return heap[0];
        }

        public int ExtractMax()
        {
            if (heap.Count == 0)
            {
                throw new InvalidOperationException(
                    "Heap is empty.");
            }

            int max = heap[0];

            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            int current = 0;

            while (true)
            {
                int left = (2 * current) + 1;
                int right = (2 * current) + 2;
                int largest = current;

                if (left < heap.Count &&
                    heap[left] > heap[largest])
                {
                    largest = left;
                }

                if (right < heap.Count &&
                    heap[right] > heap[largest])
                {
                    largest = right;
                }

                if (largest == current)
                {
                    break;
                }

                int temp = heap[current];
                heap[current] = heap[largest];
                heap[largest] = temp;

                current = largest;
            }

            return max;
        }
    }
}
