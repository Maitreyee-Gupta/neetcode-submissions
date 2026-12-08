public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        Dictionary<int,int> pair = new Dictionary<int,int>();
        int i=0;
        int j=numbers.Length-1;
        while(i<j)
        {
            if(numbers[i]+numbers[j]== target)
            {
                return[i+1,j+1];
            }
            else if(numbers[i]+numbers[j]> target)
            {
                j--;
                continue;
            }
            else if (numbers[i]+numbers[j]<target)
            {
                i++;
                continue;
            }
        }
        return [0,0];
}
}