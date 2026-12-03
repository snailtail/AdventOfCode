# Day 3  


## Part 1  
Starting to require some more thought.  
I had to think for some time before I could get a decent working algorithm in my mind for this.  

After that it was pretty straightforward. The "algorithm" is: for each row in the map, traverse the columns and if we encounter a tree, go downwards from there and if we find a tree there somewhere in the same column, send these two coordinates to a method which checks for the opposite coordinates in a valid square (same distance "to the right" from both rows) and return a bool indicating if it's valid or not.

## Part 2   
Ah.. hell no. Just ... no. We're not rotating stuff today Satan. Nice try. Maybe I'll come back to this if I feel I need to lower my self esteem or something.