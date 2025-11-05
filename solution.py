class Solution:
    def balancedStringSplit(self, s):
        r = 0
        l = 0
        ret = 0
        for c in s:
            if c == "R":
                r += 1
            else:
                l += 1
            
            if r == l:
                ret += 1
                r = 0
                l = 0
        
        return ret
