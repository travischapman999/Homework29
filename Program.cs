using Homework29;

public class Program
{
	public static void Main()
	{
		SimpleStack<int> simpleStack = new SimpleStack<int>();
		simpleStack.Push(1);
		simpleStack.Push(2);
		simpleStack.Push(3);
		simpleStack.Count();
		simpleStack.Peek();
		simpleStack.Pop();
		simpleStack.Pop();
		simpleStack.Peek();
		simpleStack.Count();
	}
}