using System;
using System.Collections.Generic;
using System.Text;

namespace Homework29
{
	public class SimpleStack<T>
	{
		List<T> ListOfItems { get; set; } = new List<T>();
		public void Push(T item)
		{
			ListOfItems.Add(item);
		}
		public void Pop()
		{
			Console.WriteLine($"Popping: {ListOfItems[ListOfItems.Count - 1]}");
			ListOfItems.RemoveAt(ListOfItems.Count - 1);
		}
		public void Peek()
		{
			Console.WriteLine($"Peeking: {ListOfItems[ListOfItems.Count - 1]}");
		}
		public void Count()
		{
			Console.WriteLine($"There is/are {ListOfItems.Count} item(s) in your stack");
		}
	}
}
