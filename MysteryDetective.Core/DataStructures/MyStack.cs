
using System;
using System.Collections.Generic;

namespace MysteryDetective.Core.DataStructures
{
    public class MyStack
    {
        private List<string> items;

        public MyStack()
        {
            items = new List<string>();
        }

        public int Count
        {
            get { return items.Count; }
        }

        // Add an action
        public void Push(string action)
        {
            items.Add(action);
        }

        // Remove the latest action
        public string Pop()
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Stack is empty.");
            }

            int lastIndex = items.Count - 1;

            string action = items[lastIndex];

            items.RemoveAt(lastIndex);

            return action;
        }

        // View the latest action
        public string Peek()
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Stack is empty.");
            }

            return items[items.Count - 1];
        }

        // Check whether stack is empty
        public bool IsEmpty()
        {
            return items.Count == 0;
        }
    }
}
