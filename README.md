# C# Interview Practice

A comprehensive collection of LeetCode problem solutions in C#, organized by category. This project mirrors the Java interview practice repository but implemented in C# with .NET best practices.

## 🚀 Quick Start

### Prerequisites
- .NET SDK 6.0 or higher

### Running the Solutions

1. **Clone the repository**
   ```bash
   git clone https://github.com/dudumrk2/csharp-interview-practice.git
   cd csharp-interview-practice/InterviewPractice
   ```

2. **Run a specific solution**
   ```bash
   # Run TwoSum
   dotnet run --project . Arrays.TwoSum
   
   # Run BinarySearch
   dotnet run --project . Searching.BinarySearch
   
   # Run any other solution by specifying the namespace and class
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

## 📂 Project Structure

```
InterviewPractice/
├── Arrays/
│   ├── TwoSum.cs                    # LeetCode #1
│   └── RemoveDuplicates.cs          # LeetCode #26
├── DP/
│   └── ClimbingStairs.cs            # LeetCode #70
├── LinkedLists/
│   └── ReverseLinkedList.cs         # LeetCode #206
├── Searching/
│   └── BinarySearch.cs              # LeetCode #704
├── Strings/
│   └── ValidPalindrome.cs           # LeetCode #125
├── Trees/
│   └── MaxDepthBinaryTree.cs        # LeetCode #104
└── Utils/
    ├── ListNode.cs                  # Linked list helper
    └── TreeNode.cs                  # Binary tree helper
```

## 📚 Problem Categories

### Arrays
- **Two Sum** - Hash map approach, O(n) time
- **Remove Duplicates** - Two pointer technique

### Dynamic Programming
- **Climbing Stairs** - Bottom-up DP, memoization, space optimization

### Linked Lists
- **Reverse Linked List** - Iterative and recursive approaches

### Searching
- **Binary Search** - Iterative and recursive implementations

### Strings
- **Valid Palindrome** - Two pointer technique with character filtering

### Trees
- **Maximum Depth of Binary Tree** - DFS and BFS approaches

## 🎯 Key Features

- ✅ **Clean Code**: Well-documented with XML documentation comments
- ✅ **Multiple Approaches**: Often includes brute force and optimized solutions
- ✅ **Time & Space Complexity**: Clearly stated for each solution
- ✅ **Test Cases**: Each solution includes comprehensive test cases
- ��� **C# Best Practices**: Uses nullable reference types, proper naming conventions
- ✅ **Helper Classes**: Reusable ListNode and TreeNode utilities

## 💡 Usage Example

```csharp
using InterviewPractice.Arrays;

var solution = new TwoSum();
int[] nums = { 2, 7, 11, 15 };
int target = 9;
int[] result = solution.Solution(nums, target);
Console.WriteLine($"[{string.Join(", ", result)}]"); // Output: [0, 1]
```

## 🔧 C# Language Features Used

- Nullable reference types (`?`)
- Dictionary and generic collections
- LINQ (where applicable)
- Extension methods
- Value tuples
- Pattern matching
- XML documentation comments

## 📖 Learning Path

1. **Start with Arrays**: TwoSum, RemoveDuplicates
2. **Move to Searching**: BinarySearch
3. **Practice Strings**: ValidPalindrome
4. **Learn Linked Lists**: ReverseLinkedList
5. **Understand Trees**: MaxDepthBinaryTree
6. **Master DP**: ClimbingStairs

## 🤝 Contributing

Feel free to add more problems or improve existing solutions!

## 📝 Notes

- Each solution is self-contained with its own `Main` method for easy testing
- Solutions follow LeetCode problem descriptions and constraints
- Helper utilities (ListNode, TreeNode) are in the Utils namespace

## 🔗 Related Projects

- [Java Interview Practice](https://github.com/dudumrk2/java-interview-practice)

## 📄 License

This project is open source and available for educational purposes.

---

**Happy Coding! 🚀**

