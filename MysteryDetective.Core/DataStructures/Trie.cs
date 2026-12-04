
using System;
using System.Collections.Generic;

namespace MysteryDetective.Core.DataStructures
{
    public class Trie
    {
        private class TrieNode
        {
            public Dictionary<char, TrieNode> Children;
            public bool IsEndOfWord;

            public TrieNode()
            {
                Children = new Dictionary<char, TrieNode>();
                IsEndOfWord = false;
            }
        }

        private TrieNode root;

        public Trie()
        {
            root = new TrieNode();
        }

        // Insert a word into Trie
        public void Insert(string word)
        {
            if (string.IsNullOrWhiteSpace(word))
            {
                return;
            }

            word = word.ToLower();

            TrieNode current = root;

            for (int i = 0; i < word.Length; i++)
            {
                char character = word[i];

                if (!current.Children.ContainsKey(character))
                {
                    current.Children.Add(
                        character, new TrieNode());
                }

                current = current.Children[character];
            }

            current.IsEndOfWord = true;
        }

        // Search words using a prefix
        public List<string> SearchByPrefix(string prefix)
        {
            List<string> results = new List<string>();

            if (prefix == null)
            {
                return results;
            }

            prefix = prefix.ToLower();

            TrieNode current = root;

            for (int i = 0; i < prefix.Length; i++)
            {
                char character = prefix[i];

                if (!current.Children.ContainsKey(character))
                {
                    return results;
                }

                current = current.Children[character];
            }

            CollectWords(current, prefix, results);

            return results;
        }

        // Collect all words starting from a prefix
        private void CollectWords(
            TrieNode node,
            string currentWord,
            List<string> results)
        {
            if (node.IsEndOfWord)
            {
                results.Add(currentWord);
            }

            foreach (KeyValuePair<char, TrieNode> item
                in node.Children)
            {
                CollectWords(
                    item.Value,
                    currentWord + item.Key,
                    results);
            }
        }
    }
}
