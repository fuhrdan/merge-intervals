//*****************************************************************************
//** 56. Merge Intervals                                      (CPP) leetcode **
//*****************************************************************************
//** Intervals crowd like moments in time, side by side they stand,          **
//** Overlaps blend together like waves upon the sand.                       **
//** Sort them, sweep them, let only clean borders remain                    **
//** A tidy map of ranges, freed from chaos' reign.                          **
//*****************************************************************************

class Solution {
public:
    vector<vector<int>> merge(vector<vector<int>>& intervals) {
        sort(intervals.begin(), intervals.end()); 
        vector<vector<int>> res; 
        for(auto vec:intervals){
          if(res.empty() || res.back()[1]<vec[0]) res.push_back(vec); 
          else res.back()[1] = max(res.back()[1], vec[1]); 
        }
        return res;         
    }
};

//*****************************************************************************
//** Classic C                                                               **
//*****************************************************************************
/**
 * Return an array of arrays of size *returnSize.
 * The sizes of the arrays are returned as *returnColumnSizes array.
 * Note: Both returned array and *columnSizes array must be malloced, assume caller calls free().
 */
static int cmp(const void* a, const void* b)
{
    int* x = *(int**)a;
    int* y = *(int**)b;
    return x[0] - y[0];
}

int** merge(int** intervals, int intervalsSize, int* intervalsColSize,
            int* returnSize, int** returnColumnSizes)
{
    qsort(intervals, intervalsSize, sizeof(int*), cmp);

    int** res = malloc(sizeof(int*) * intervalsSize);
    *returnColumnSizes = malloc(sizeof(int) * intervalsSize);

    int count = 0;

    for(int i = 0; i < intervalsSize; i++)
    {
        int start = intervals[i][0];
        int end   = intervals[i][1];

        if(count == 0 || res[count - 1][1] < start)
        {
            res[count] = malloc(sizeof(int) * 2);
            res[count][0] = start;
            res[count][1] = end;
            (*returnColumnSizes)[count] = 2;
            count++;
        }
        else
        {
            if(end > res[count - 1][1])
                res[count - 1][1] = end;
        }
    }

    *returnSize = count;
    return res;
}