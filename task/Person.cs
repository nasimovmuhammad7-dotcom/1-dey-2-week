namespace task;

public class Person
{
   public string FirstName = "";
   public string LastName = "";
   public int Age;
   public string Address = "";
   public DateTime BirthDate;   

      public string GetFullName()
        {
            return FirstName + " " + LastName;
            
        }

          public int GetBirthYear()
        {
            int DateYear = DateTime.Now.Year;
            return DateYear - Age;
        }

       
        
       

}