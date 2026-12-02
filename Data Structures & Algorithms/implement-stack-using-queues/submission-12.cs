public class MyStack {

    Queue<int> num = [];

    public MyStack() 
    {
        
    }
    
    public void Push(int x) 
    {
        // 1. Add the new item to the back
        num.Enqueue(x);
        
        // 2. Move all previous items behind the new item
        for (int i = 0; i < num.Count - 1; i++)
        {
            num.Enqueue(num.Dequeue());
        }
    }
    
    public int Pop() 
    {
        return num.Dequeue();
    }
    
    public int Top() 
    {
        return num.Peek();
    }
    
    public bool Empty() 
    {
        return num.Count == 0;
    }
}
