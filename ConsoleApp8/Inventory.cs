using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{
    public class Inventory<T>
    {
        private List<T> items;
        public Inventory()
        {
            items = new List<T>();
        }

        public void AddItem(T item)
        {
            items.Add(item);
            Console.WriteLine("Item elave edildi.");
        }
        public void RemoveItem(T item)
        {
            if (items.Contains(item))
            {
                items.Remove(item);
                Console.WriteLine("Item silindi.");
            }
            else
            {
                Console.WriteLine("Item tapilmadi");
            }
        }
        public void GetAllItems()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("bowdu");
                return;
            }

            foreach (var item in items)
            {
                Console.WriteLine(item.ToString());
            }
        }

        public T FindByIndex(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Index out of range");
                return default(T);
            }

            return items[index];
        }
    }
}
