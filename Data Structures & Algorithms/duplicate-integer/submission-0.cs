public class Solution {
    public bool hasDuplicate(int[] nums) {

  var  x=  new HashSet<int>();
    //foreach
    foreach(int i in  nums )
    {
       if(! x.Add(i))
       return true;

    }
       return false;


    }
}