public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var counts = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            counts[num] = counts.GetValueOrDefault(num) + 1;
        }

        var buckets = new List<int>[nums.Length + 1];
        foreach (var (num, freq) in counts){
            buckets[freq] ??= new List<int>();
            buckets[freq].Add(num);
        }

        var result = new List<int>();
        for(int i = buckets.Length - 1; i >= 1 && result.Count < k; i--){
            if(buckets[i] != null) 
                result.AddRange(buckets[i]);
        }

        return result.ToArray();
    }
}
