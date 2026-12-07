public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        int j=0;
        //int[] arr = new int[2001];
        int[] output= new int[k];
        Dictionary<int,int> dict = new Dictionary<int,int>();
        while(j<nums.Length)
        {
            if (dict.TryGetValue(nums[j],out int count))
            {
                dict[nums[j]]++;

            }
            else
            dict.Add(nums[j],1);
            j++;
        }
        /*var desc = dict.OrderByDescending(dict => dict.Value).ToList();
        j=0;
        foreach(var a in desc)
        {
            if(j<k)
            output[j++]=(a.Key);
            else
            break;
        }*/
        var heap = new PriorityQueue<int, int>();
        foreach (var (num, count) in dict) {
            heap.Enqueue(num, count);
            if (heap.Count > k)
                heap.Dequeue();   // drop the least frequent
        }
        //var output = new int[k];
        for (int i = k - 1; i >= 0; i--)
            output[i] = heap.Dequeue();  
        return output;
    }
}