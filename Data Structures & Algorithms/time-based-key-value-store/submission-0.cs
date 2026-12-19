public class TimeMap {
    Dictionary<string, List<(int, string)>> dict;
    public TimeMap() {
        dict = new Dictionary<string, List<(int, string)>>();
    }
    
    public void Set(string key, string value, int timestamp) {
        if(!dict.ContainsKey(key)) dict[key] = new List<(int, string)>();
        dict[key].Add((timestamp, value));
    }
    
    public string Get(string key, int timestamp) {
        if(!dict.ContainsKey(key)) return "";
        string ans = "";
        var list = dict[key];
        int l=0;
        int r=list.Count-1;
        while(l<=r){
            int m = l + (r-l)/2;
            if(list[m].Item1>timestamp) r=m-1;
            else if(list[m].Item1<timestamp){
                ans = list[m].Item2;
                l=m+1;
            }else{
                return list[m].Item2;
            }
        }
        return ans;
    }
}
