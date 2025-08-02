using System;
using HPCakes.Models;

public class NullCategory : category
{
    public NullCategory()
    {
        this.id = 0;  
        this.name = "Unknown Category"; 
        this.meta = "No Meta";
        this.hide = false;  
        this.order = 0; 
        this.datebegin = DateTime.Now;  
    }
}
