public class Solution {
    public int EvalRPN(string[] tokens) {
        Stack<int> nums = new Stack<int>();

        foreach(var token in tokens){
            if("+-*/".Contains(token)){
                // calculateValues calc in reverse order 
                // (a, b, "-") => (b - a)
                var res = calculateValues(nums.Pop(), nums.Pop(), token);
                nums.Push(res);
            }
            else nums.Push(int.Parse(token));
        }

        return nums.Pop();
    }

    private int calculateValues(int a, int b, string token){
        if(token == "-") return b - a;
        if(token == "*") return b * a;
        if(token == "/") return b / a;
        return b + a;
    }
}
