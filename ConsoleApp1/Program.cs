using System;
using System.Collections.Generic;

namespace LibrarySystemProject
{
    // ==========================================
    // 1. 資料模型與基本資料結構 (Data Models)
    // ==========================================

    /// <summary>
    /// 書籍類別
    /// 包含書籍基本資料以及預約排隊的 Queue
    /// </summary>
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public bool IsBorrowed { get; set; }

        // 【資料結構使用 - Queue】
        // 用途：處理讀者預約排隊。當書籍被借出時，其他想借的人進入 Queue 排隊。
        // 原因：Queue 具有先進先出 (FIFO) 的特性，符合排隊公平原則。
        public Queue<string> ReservationQueue { get; set; }

        public Book(int id, string title)
        {
            BookId = id;
            Title = title;
            IsBorrowed = false;
            ReservationQueue = new Queue<string>();
        }
    }

    // ==========================================
    // 2. 自定義資料結構實作 (Custom Data Structures)
    // ==========================================

    /// <summary>
    /// 【資料結構使用 - Linked List】節點
    /// 用於記錄借閱歷史
    /// </summary>
    public class LogNode
    {
        public string Message { get; set; }
        public string Time { get; set; }
        public LogNode Next { get; set; }

        public LogNode(string msg)
        {
            Message = msg;
            Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Next = null;
        }
    }

    /// <summary>
    /// 【資料結構使用 - Linked List】實作
    /// 用途：記錄所有的系統操作日誌（借書、還書紀錄）。
    /// 原因：Linked List 插入新紀錄（特別是從頭插入）效率高 O(1)，且不需要預先分配連續記憶體空間。
    /// </summary>
    public class OperationLogList
    {
        private LogNode head;

        public void AddLog(string message)
        {
            LogNode newNode = new LogNode(message);
            // 將新節點加到最前面 (最新的紀錄在最上面)
            newNode.Next = head;
            head = newNode;
        }

        public void DisplayLogs()
        {
            Console.WriteLine("\n--- 系統操作紀錄 (Linked List) ---");
            LogNode current = head;
            while (current != null)
            {
                Console.WriteLine($"[{current.Time}] {current.Message}");
                current = current.Next;
            }
            Console.WriteLine("----------------------------------");
        }
    }

    /// <summary>
    /// 【資料結構使用 - Binary Search Tree】節點
    /// </summary>
    public class BSTNode
    {
        public Book Data { get; set; }
        public BSTNode Left { get; set; }
        public BSTNode Right { get; set; }

        public BSTNode(Book book)
        {
            Data = book;
            Left = null;
            Right = null;
        }
    }

    /// <summary>
    /// 【資料結構使用 - Binary Search Tree (BST)】實作
    /// 用途：依據書籍 ID 進行快速儲存與搜尋。
    /// 原因：BST 在平均情況下，搜尋、插入的時間複雜度為 O(log n)，比陣列線性搜尋 O(n) 快。
    /// </summary>
    public class BookBST
    {
        public BSTNode Root { get; private set; }

        public void Insert(Book book)
        {
            Root = InsertRec(Root, book);
        }

        private BSTNode InsertRec(BSTNode root, Book book)
        {
            if (root == null)
            {
                return new BSTNode(book);
            }

            if (book.BookId < root.Data.BookId)
            {
                root.Left = InsertRec(root.Left, book);
            }
            else if (book.BookId > root.Data.BookId)
            {
                root.Right = InsertRec(root.Right, book);
            }
            // 若 ID 重複則不處理 (假設 ID 唯一)
            return root;
        }

        public Book Search(int id)
        {
            return SearchRec(Root, id);
        }

        private Book SearchRec(BSTNode root, int id)
        {
            if (root == null || root.Data.BookId == id)
            {
                return root?.Data;
            }

            if (id < root.Data.BookId)
                return SearchRec(root.Left, id);

            return SearchRec(root.Right, id);
        }

        // 簡單的中序走訪 (In-Order Traversal) 來列出所有書籍
        public void DisplayAll(BSTNode root)
        {
            if (root != null)
            {
                DisplayAll(root.Left);
                string status = root.Data.IsBorrowed ? "[外借中]" : "[在架上]";
                string reserveInfo = root.Data.ReservationQueue.Count > 0 ? $" (預約人數: {root.Data.ReservationQueue.Count})" : "";
                Console.WriteLine($"ID: {root.Data.BookId} | 書名: {root.Data.Title} {status}{reserveInfo}");
                DisplayAll(root.Right);
            }
        }
    }

    // ==========================================
    // 3. 系統管理類別 (System Manager)
    // ==========================================

    public class LibraryManager
    {
        private BookBST bookByIdTree; // BST: 用 ID 找書
        private Dictionary<string, Book> bookByTitleMap; // Hash Table: 用書名找書
        private OperationLogList historyLogs; // Linked List: 紀錄歷史

        public LibraryManager()
        {
            bookByIdTree = new BookBST();

            // 【資料結構使用 - Hash Table】
            // C# 的 Dictionary 底層即為 Hash Table。
            // 用途：依據「書名」快速查詢書籍物件。
            // 原因：Hash Table 的搜尋時間複雜度接近 O(1)，適合用字串(書名)當 Key 來查找。
            bookByTitleMap = new Dictionary<string, Book>();

            historyLogs = new OperationLogList();

            // 初始化一些測試資料
            AddBook(101, "資料結構導論");
            AddBook(105, "演算法圖解");
            AddBook(102, "C#程式設計");
            AddBook(109, "人工智慧基礎");
            AddBook(103, "作業系統原理");
        }

        // 新增書籍
        public void AddBook(int id, string title)
        {
            if (bookByTitleMap.ContainsKey(title))
            {
                Console.WriteLine("錯誤：該書名已存在。");
                return;
            }
            if (bookByIdTree.Search(id) != null)
            {
                Console.WriteLine("錯誤：該 ID 已存在。");
                return;
            }

            Book newBook = new Book(id, title);

            // 存入 BST
            bookByIdTree.Insert(newBook);
            // 存入 Hash Table
            bookByTitleMap[title] = newBook;

            Console.WriteLine($"成功新增書籍: {title} (ID: {id})");
            historyLogs.AddLog($"新增書籍 ID: {id}, 名稱: {title}");
        }

        // 查詢書籍 (By ID) - 使用 BST
        public void SearchBookById(int id)
        {
            var book = bookByIdTree.Search(id);
            if (book != null)
            {
                PrintBookInfo(book);
            }
            else
            {
                Console.WriteLine("查無此 ID 的書籍。");
            }
        }

        // 查詢書籍 (By Title) - 使用 Hash Table
        public void SearchBookByTitle(string title)
        {
            if (bookByTitleMap.ContainsKey(title))
            {
                PrintBookInfo(bookByTitleMap[title]);
            }
            else
            {
                Console.WriteLine("查無此名稱的書籍。");
            }
        }

        // 借閱書籍
        public void BorrowBook(string title, string userName)
        {
            if (!bookByTitleMap.ContainsKey(title))
            {
                Console.WriteLine("錯誤：找不到這本書。");
                return;
            }

            Book book = bookByTitleMap[title];

            if (book.IsBorrowed)
            {
                Console.WriteLine($"書籍《{book.Title}》已被借出。");
                Console.Write($"是否要預約排隊 (Queue)? (y/n): ");
                string choice = Console.ReadLine();
                if (choice.ToLower() == "y")
                {
                    book.ReservationQueue.Enqueue(userName);
                    Console.WriteLine($"{userName} 已加入預約隊伍。目前排隊人數: {book.ReservationQueue.Count}");
                    historyLogs.AddLog($"{userName} 預約了書籍: {book.Title}");
                }
            }
            else
            {
                // 若有人預約，且借書的人不是預約順位第一人 (這裡簡化邏輯：若有預約，必須是隊列頭的人才能借)
                if (book.ReservationQueue.Count > 0)
                {
                    string nextUser = book.ReservationQueue.Peek();
                    if (nextUser != userName)
                    {
                        Console.WriteLine($"這本書目前被預約中，優先保留給: {nextUser}");
                        return;
                    }
                    else
                    {
                        // 是預約的那個人，將其移出隊列
                        book.ReservationQueue.Dequeue();
                    }
                }

                book.IsBorrowed = true;
                Console.WriteLine($"{userName} 成功借閱《{book.Title}》！");
                historyLogs.AddLog($"{userName} 借閱了書籍: {book.Title}");
            }
        }

        // 歸還書籍
        public void ReturnBook(string title)
        {
            if (!bookByTitleMap.ContainsKey(title))
            {
                Console.WriteLine("錯誤：圖書館系統中無此書。");
                return;
            }

            Book book = bookByTitleMap[title];
            if (!book.IsBorrowed)
            {
                Console.WriteLine("錯誤：這本書目前在庫，並未被借出。");
                return;
            }

            book.IsBorrowed = false;
            Console.WriteLine($"《{book.Title}》已歸還。");
            historyLogs.AddLog($"書籍歸還: {book.Title}");

            // 檢查是否有預約 (Queue)
            if (book.ReservationQueue.Count > 0)
            {
                string nextUser = book.ReservationQueue.Peek();
                Console.WriteLine($"*** 通知 ***：此書有預約，系統已保留給 {nextUser}，請通知其來取書。");
            }
        }

        // 顯示所有書籍 (使用 BST 的 In-Order Traversal)
        public void ShowAllBooks()
        {
            Console.WriteLine("\n--- 目前館藏書籍清單 (依 ID 排序) ---");
            bookByIdTree.DisplayAll(bookByIdTree.Root);
            Console.WriteLine("-------------------------------------");
        }

        // 顯示歷史紀錄
        public void ShowHistory()
        {
            historyLogs.DisplayLogs();
        }

        private void PrintBookInfo(Book book)
        {
            string status = book.IsBorrowed ? "外借中" : "在架上";
            Console.WriteLine($"[查詢結果] ID: {book.BookId} | 書名: {book.Title} | 狀態: {status}");
            if (book.ReservationQueue.Count > 0)
            {
                Console.Write("預約名單: ");
                foreach (var name in book.ReservationQueue)
                {
                    Console.Write(name + " -> ");
                }
                Console.WriteLine("END");
            }
        }
    }

    // ==========================================
    // 4. 主程式 (Main Program)
    // ==========================================

    class Program
    {
        static void Main(string[] args)
        {
            LibraryManager libManager = new LibraryManager();
            bool running = true;

            Console.WriteLine("========================================");
            Console.WriteLine("   線上書籍管理系統 (Data Structure Project)");
            Console.WriteLine("========================================");

            while (running)
            {
                Console.WriteLine("\n請選擇功能：");
                Console.WriteLine("1. 新增書籍 (Add Book)");
                Console.WriteLine("2. 查詢書籍 - 依 ID (Search by ID - BST)");
                Console.WriteLine("3. 查詢書籍 - 依 書名 (Search by Title - Hash Table)");
                Console.WriteLine("4. 借閱書籍 (Borrow - Queue for reservation)");
                Console.WriteLine("5. 歸還書籍 (Return)");
                Console.WriteLine("6. 顯示所有書籍 (Show All)");
                Console.WriteLine("7. 檢視系統操作紀錄 (Show Logs - Linked List)");
                Console.WriteLine("0. 離開系統 (Exit)");
                Console.Write("輸入選項: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Write("請輸入書籍 ID (數字): ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.Write("請輸入書名: ");
                            string title = Console.ReadLine();
                            libManager.AddBook(id, title);
                        }
                        else
                        {
                            Console.WriteLine("ID 格式錯誤。");
                        }
                        break;

                    case "2":
                        Console.Write("請輸入要查詢的 ID: ");
                        if (int.TryParse(Console.ReadLine(), out int searchId))
                        {
                            libManager.SearchBookById(searchId);
                        }
                        break;

                    case "3":
                        Console.Write("請輸入要查詢的書名: ");
                        string searchTitle = Console.ReadLine();
                        libManager.SearchBookByTitle(searchTitle);
                        break;

                    case "4":
                        Console.Write("輸入書名: ");
                        string borrowTitle = Console.ReadLine();
                        Console.Write("輸入借閱者姓名: ");
                        string user = Console.ReadLine();
                        libManager.BorrowBook(borrowTitle, user);
                        break;

                    case "5":
                        Console.Write("輸入歸還書名: ");
                        string returnTitle = Console.ReadLine();
                        libManager.ReturnBook(returnTitle);
                        break;

                    case "6":
                        libManager.ShowAllBooks();
                        break;

                    case "7":
                        libManager.ShowHistory();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("系統關閉。");
                        break;

                    default:
                        Console.WriteLine("無效的選項，請重新輸入。");
                        break;
                }
            }
        }
    }
}