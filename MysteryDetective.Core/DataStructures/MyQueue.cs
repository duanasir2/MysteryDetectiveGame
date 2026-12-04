
using System;
using System.Collections.Generic;

namespace MysteryDetective.Core.DataStructures
{
    public class MyQueue
    {
        private Queue<string> items;

        public MyQueue()
        {
            items = new Queue<string>();
        }

        public int Count
        {
            get { return items.Count; }
        }

        // Add item at the end
        public void Enqueue(string item)
        {
            items.Enqueue(item);
        }

        // Remove the first item
        public string Dequeue()
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Queue is empty.");
            }

            return items.Dequeue();
        }

        // View the first item
        public string Peek()
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Queue is empty.");
            }

            return items.Peek();
        }

        // Check whether queue is empty
        public bool IsEmpty()
        {
            return items.Count == 0;
        }
    }
}
