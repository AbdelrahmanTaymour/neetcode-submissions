public class Solution {
    public bool IsValid(string s) {
        Stack<char> stack = new Stack<char>();
        foreach(var c in s){
            switch(c){
                case '[':
                case '{':
                case '(':
                    stack.Push(c);
                    break;
                case ']':
                case '}':
                case ')':
                    if(stack.Count == 0 || !isValidPair(stack.Pop(), c))
                        return false;
                    break;
            }
        }
        return stack.Count == 0;
    }

    private bool isValidPair(char open, char close) {
        return (open == '(' && close == ')') ||
               (open == '[' && close == ']') ||
               (open == '{' && close == '}');
    }
}
