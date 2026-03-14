namespace task;

public class Student
{
    public string Name = "";
    public int  GradeLevel;
    public   int[]  TestScores;

    public double GetAvarage()
    {
        int sum =0;
        
        foreach(int item in TestScores )
        {
            sum += item;
        }

        return sum / TestScores.Length;
    }
}
