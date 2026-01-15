using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit4.CollectionsLib;

namespace Test3_2026_Ans
{
    class Program
    {
        public static Node<int> CreateChain()
        {
            Node<int> chain = new Node<int>(-999);
            Console.WriteLine("enter a number");
            int num = int.Parse(Console.ReadLine());// קליטת מספר
            Node<int> pos = chain;
            while (num != -999)
            {
                pos.SetNext(new Node<int>(num));
                pos = pos.GetNext();
                Console.WriteLine("enter another a number");
                num = int.Parse(Console.ReadLine());// קליטת מספר
            }
            chain = chain.GetNext();
            return chain;
        }
        //// טענת כניסה: מערך של ערכים גנרי
        // טענת יציאה: הפעולה יוצרת ומחזירה שרשרת חוליות גנרית בהתאם לטיפוס המערך 
        public static Node<int> GetList(int[] arr)
        {
            // בניית השרשרת
            Node<int> lst = new Node<int>(arr[0]);
            Node<int> pos = lst;
            for (int i = 1; i < arr.Length; i++)
            {
                pos.SetNext(new Node<int>(arr[i]));
                pos = pos.GetNext();
            }
            return lst;
        }


        // Sum of all Nodes
        public static int SumValuesNodes(Node<int> lst)
        {
            int sum = 0;
            while (lst != null)
            {
                sum += lst.GetValue();
                lst = lst.GetNext();
            }
            return sum;
        }
        // Count of all Nodes
        public static int CountNodes(Node<int> lst)
        {
            int count = 0;
            while (lst != null)
            {
                count++;
                lst = lst.GetNext();
            }
            return count;
        }
        // בסדר הפוך
        public static Node<int> GetListBack(int[] arr)
        {
            // בניית השרשרת
            Node<int> lst = new Node<int>(arr[0]);

            for (int i = 1; i < arr.Length; i++)
            {
                lst = new Node<int>(arr[i], lst);
            }

            return lst;
        }
        // טענת כניסה:הפעולה קולטת מספרים שלמים עד ל -999
        // טענת יציאה:הפעולה תחזיר שרשרת חוליות בסדר הפוך לסדר קליטתם
        public static Node<int> CreateOpositeList()
        {
            Node<int> chain = null;
            Console.WriteLine("enter a number - to stop -999");
            int num = int.Parse(Console.ReadLine());
            while (num != -999)
            {
                chain = new Node<int>(num, chain);
                Console.WriteLine("enter another number - to stop -999");
                num = int.Parse(Console.ReadLine());
            }
            return chain;
        }
        // הפעולה מקבלת כפרמטר שרשרת חוליות ממוינת בסדר עולה ומספר שלם
        // הפעולה מכניסה את המספר במקום המתאים בשרשרת
        public static Node<int> InsertToUpChain(Node<int> lst, int num)
        {
            Node<int> pos = lst; // שומרים את ההצבעה לראש השרשרת מבלי לפגוע בה
                                 // כשהמספר קטן מערך החולייה הראשונה:
                                 // מקרה מיוחד
            if (num < lst.GetValue())
                lst = new Node<int>(num, lst); // דוחפים את החולייה החדשה לראש השרשרת
            else  // מקרה רגיל - מחפשים מיקום בתוך השרשרת
            {
                // כל עוד יש לנו חולייה הבאה וכן הערך של החולייה הבאה עדיין קטן מהמספר
                while (pos.GetNext() != null && pos.GetNext().GetValue() < num)
                {
                    pos = pos.GetNext(); // מתקדמים צעד קדימה בשרשרת
                }
                // יצאנו מהלולאה, אז אנחנו במקום המתאים להוסיף את החולייה החדשה במיקום הזה
                // גם אם הגענו לסוף השרשרת-החולייה האחרונה, אז ברור שצריך להוסיף את החולייה בסוף הזה
                //set the next to a new node with his next as the next of pos!!
                pos.SetNext(new Node<int>(num, pos.GetNext()));

            }
            return lst;  // return the original list after the update!
        }
        // הפעולה מקבלת כפרמטר שרשרת חוליות ממוינת בסדר יורד ומספר שלם
        // הפעולה מכניסה את המספר במקום המתאים בשרשרת
        public static Node<int> InsertToDownChain(Node<int> lst, int num)
        {
            // כיתבו את גוף הפעולה
            return lst;
        }
        // פונקציה ליצירת רשימה מקושרת (linked List) בסדר קלט
        // טענות כניסה: אין
        // טענות יציאה: מחזירה את ראש הרשימה שנבנתה
        public static Node<int> MakeNodes()
        {
            Console.WriteLine("Please insert your first Number:");
            int num = int.Parse(Console.ReadLine());
            Node<int> Chain = new Node<int>(num);  // יצירת הנוד הראשון
            Node<int> current = Chain;
            Console.WriteLine("Insert -404 to stop, insert your Number:");
            num = int.Parse(Console.ReadLine());
            while (num != -404)// יוצאים מהלולאה אם הוזן -404
            {
                current.SetNext(new Node<int>(num)); // מחברים את הנוד הבא
                current = current.GetNext(); // מעדכנים את current לנוד החדש
                                             // קולטים עוד מספר
                Console.WriteLine("Insert -404 to stop, insert your Number:");
                num = int.Parse(Console.ReadLine());
            }
            return Chain;
        }
        // פעולה שמחפשת ערך כלשהו בשרשרת חוליות
        public static bool InList(Node<int> lst, int n)
        {
            //??????? 
            //
            //גוף הפעולה
            //
            return true;
        }
        // פעולה שבודקת האם השרשרת מאוזנת - שאלה 1
        public static bool IsBalanced(Node<int> lst)
        {
            //??????? 
            //
            //גוף הפעולה
            //
            return true;

        }
        // פעולה המחזירה תור של CountNum - שאלה 2
        //??????? 
        //
        //גוף הפעולה
        //
        static void Main(string[] args)
        {

            //Console.WriteLine(lst2.ToString());

            // שאלה 1
            int[] arr1_a = { 9, 7, 5, 2, 6, 9, 2, 7, 5 };
            int[] arr1_b = { 9, 7, 5, 1, 6, 9, 2, 7, 5 };
            int[] arr1_c = { 9, 7, 5, 2, 9, 2, 7, 5 };
            Node<int> lst1_a = GetList(arr1_a);
            Console.WriteLine(lst1_a.ToString());
            Console.WriteLine("lst1_a - Balanced is: " + IsBalanced(lst1_a));

            Node<int> lst1_b = GetList(arr1_b);
            Console.WriteLine(lst1_b.ToString());
            Console.WriteLine("lst1_b - Balanced is: " + IsBalanced(lst1_b));

            Node<int> lst1_c = GetList(arr1_c);
            Console.WriteLine(lst1_c.ToString());
            Console.WriteLine("lst1_c - Balanced is: " + IsBalanced(lst1_c));

            // שאלה 2
            int[] arr2_a = { 9, 7, 9, 7, 5, 9, 3, 3, 7, 5 };
            int[] arr2_b = { 9, 7, 5, 1, 6, 9, 2, 7, 5 };

            Node<int> lst2_a = GetList(arr2_a);
            //Console.WriteLine(lst1_a.ToString());
            Node<int> lst2_b = GetList(arr2_b);
            //Console.WriteLine(lst2_b.ToString());


            Console.ReadKey();
        }
    }
}

