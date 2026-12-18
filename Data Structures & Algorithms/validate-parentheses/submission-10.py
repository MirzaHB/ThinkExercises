class Solution:
    def isValid(self, s: str) -> bool:
        if len(s) == 0:
            return False
        
        stack = []
        
        for i in range(len(s)):
            current = s[i]
            if current in ("[{("):
                stack.append(current)
            elif current == (")"):
                if len(stack) == 0:
                    return False
                if stack[-1] == ("("):
                    stack.pop()
                else: return False
            elif current == ("]"):
                if len(stack) == 0:
                    return False
                if stack[-1] == ("["):
                    stack.pop()
                else: return False
            elif current == ("}"):
                if len(stack) == 0:
                    return False
                if stack[-1] == ("{"):
                    stack.pop()
                else: return False
            else:
                return False

        if len(stack) != 0:
            return False
        return True