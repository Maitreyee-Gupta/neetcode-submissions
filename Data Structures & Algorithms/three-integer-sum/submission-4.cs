public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        int i=0,j=i+1,k=nums.Length-1;
        List<List<int>> output = new List<List<int>>();
        Array.Sort(nums);
        while (i<nums.Length)
        {
            j=i+1;
            k=nums.Length-1;
            int target = nums[i];
            if (j==i || k==i)
            {
                i++;
                continue;
            }
            //j=i+1;
            while(j<k)
            {
                if(nums[i]+ nums[j]+ nums[k]==0)
                {
                    int min = nums[i] < nums[j]? (nums[i] < nums[k] ? nums[i] : nums[k]): (nums[j] < nums[k] ? nums[j] : nums[k]);
                    int max = nums[i] > nums[j]? (nums[i] > nums[k] ? nums[i] : nums[k]): (nums[j] > nums[k] ? nums[j] : nums[k]);
                    int mid =nums[i]+nums[j]+nums[k]-min-max;
                    List<int> arr =[min,mid,max];
                    var con= false;
                    foreach(var a in output)
                    {
                        if(a[0]== arr[0]&& a[1]== arr[1] && a[2]== arr[2])
                        {con=true;
                        break;
                        }
                    }
                    if(!con)
                        output.Add(arr);
                    j++;
                    continue;
                }
                else if(nums[i]+ nums[j]+ nums[k]>0)
                {
                    k--;
                    continue;
                }
                else
                j++;
                continue;
            }
            i++;
        }
        return output;
    }
}
