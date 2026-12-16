public class MinStack {
    private Stack<int> _stack;
    private Stack<int> _minValueTrack;

    public MinStack() {
        _stack = new();
        _minValueTrack = new();
    }
    
    public void Push(int val) {
        _stack.Push(val);
        if(_minValueTrack.Count == 0 || val <= _minValueTrack.Peek())
            _minValueTrack.Push(val);
    }
    
    public void Pop() {
        if(_stack.Count > 0){
            int popped = _stack.Pop();
            if(_minValueTrack.Count > 0 && popped == _minValueTrack.Peek())
                _minValueTrack.Pop();
        }
    }
    
    public int Top() {
        return _stack.Peek();
    }
    
    public int GetMin() {
        return _minValueTrack.Peek();
    }
}
