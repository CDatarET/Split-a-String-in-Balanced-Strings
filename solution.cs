public class Solution {
    public int BalancedStringSplit(string s) {
        int r = 0;
        int l = 0;
        int ret = 0;
        for(int i = 0; i < s.Length; i++){
            if(s[i] == 'R'){
                r++;
            }
            else{
                l++;
            }

            if(r == l){
                ret++;
                r = 0;
                l = 0;
            }
        }
        return(ret);
    }
}
