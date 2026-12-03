public class MyStack {

    Queue<int> num = [];

    public MyStack() 
    {
        
    }
    
    public void Push(int x) 
    {
        num.Enqueue(x);
        
        for(int index = 0; index < num.Count-1; index++)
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
        if(num.Count == 0)
        {
            return true;
        }
        return false;
    }
}

/**
 * Your MyStack object will be instantiated and called as such:
 * MyStack obj = new MyStack();
 * obj.Push(x);
 * int param_2 = obj.Pop();
 * int param_3 = obj.Top();
 * bool param_4 = obj.Empty();
 */