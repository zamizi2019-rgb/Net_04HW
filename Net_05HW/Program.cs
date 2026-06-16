enum ArticleType
{
    Food,
    Electronics,
    Clothing,
    Furniture,
    Books,
    Toys,
    SportsEquipment,
    BeautyProducts,
    AutomotiveParts,
    HomeAppliances
}
enum ClientType
{
    Regular,
    VIP,
    SUPERVIP
}
enum PayType
{
    Cash,
    CreditCard,
    BankTransfer,
    MobilePayment
}
struct Article
{
    public int code;
    public string name;
    public float price;
    public ArticleType type;
}

struct Client
{
    public int clientCode;
    public string name;
    public string address;
    public string phone;//если вдруг номер будет по типу +99450...
    public int amountOfOrders;
    public float totalAmount;
    public ClientType typeOfClient;
}
struct RequestItem
{
    public Article product;
    public int amount;
}

struct Request
{
    public int code;
    public Client client;
    public DateTime date;
    public RequestItem[] items;
    public float totalAmount;
    public PayType paymentMethod;
}
// student
enum Subjects
{
    Programming,
    Administrating,
    Design 
}
struct Student
{
    public string surname;
    public string name;
    public string fathersName;
    public string group;
    public int age;
    public int[][] grades;
    public void Setmarks(Subjects subject, int index, int mark)
    {
        grades[(int)subject][index] = mark;
    }
    public int GetMarks(Subjects subject, int index)
    {
        return  grades[(int)subject][index];
    }
    public float GetAverage(Subjects subject)
    {
        int[] SubjectMarks = grades[(int)subject];
        if(SubjectMarks.Length == 0)
        {
            return 0;
        }
        int sum = 0;
        for (int i=0; i < SubjectMarks.Length; i++)
        {
            sum += SubjectMarks[i];
        }
        return (float)sum / SubjectMarks.Length;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Name: {name} {fathersName} {surname}");
        Console.WriteLine($"Group: {group}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine("Grades:");
        for (int i = 0; i < grades.Length; i++)
        {
            Console.WriteLine($"{(Subjects)i}: {string.Join(", ", grades[i])}");
        }
    }   
}

