// COM 5113 Sample Code - Nick Mitchell 2025
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PathFinderAssessment
{
    // Generic linked list class
    public class LinkedList<T>
    {
        // Only LinkedLists should know about Elements, so it can be a private class
        private class Element<U>
        {
            public U Data { get; }
            public Element<U>? Next { get; set; }

            public Element(U data)
            {
                Data = data;
                Next = null;
            }
        }

        // The head element of the list. Null if empty list
        private Element<T>? _head;
        
        // Constructor
        public LinkedList()
        {
            _head = null;
        }

        // I have provided a few methods to start you off. You WILL need to add more.

        public bool IsEmpty()
        {
            return _head == null;
        }

        public void PushFront(T data)
        {
            // create the new element from the data supplied
            Element<T> newElement = new Element<T>(data);

            // make new element's next the current head
            newElement.Next = _head;

            // make the new element the head of the list
            _head = newElement;
        }


        // Contains - returns true when data is contained in the list
        // NOTE because this is a generic Linked List, for dealing with ANY type,
        //      we cannot use x == y for comparison.
        //      use EqualityComparer<T>.Default.Equals( x, y ) instead.
        public bool Contains(T data)
        {
            Element<T>? currentElement = _head;
            bool found = false;

            while (currentElement != null && !found) // stop when we have either reached the end, or found what we're looking for
            {
                if (EqualityComparer<T>.Default.Equals(currentElement.Data, data))
                {
                    found = true; // flag when we gave found the element
                }
                currentElement = currentElement.Next;
            }

            return found;
        }

        // TODO: Add more methods so the list can be accessed from both ends, and any more you need.
    }
}
