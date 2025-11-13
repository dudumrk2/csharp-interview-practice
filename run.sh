#!/bin/bash

# C# Interview Practice - Run Script
# This script helps you build and run different solutions

echo "╔════════════════════════════════════════════════╗"
echo "║   C# Interview Practice - Solution Runner     ║"
echo "╚════════════════════════════════════════════════╝"
echo ""

# Navigate to the InterviewPractice directory
cd InterviewPractice

# Check if a solution name was provided
if [ -z "$1" ]; then
    echo "Running default menu..."
    dotnet run
else
    case "$1" in
        "twosum"|"TwoSum")
            echo "Running TwoSum solution..."
            dotnet run --no-build Arrays/TwoSum.cs
            ;;
        "removeduplicates"|"RemoveDuplicates")
            echo "Running RemoveDuplicates solution..."
            dotnet run --no-build Arrays/RemoveDuplicates.cs
            ;;
        "climbingstairs"|"ClimbingStairs")
            echo "Running ClimbingStairs solution..."
            dotnet run --no-build DP/ClimbingStairs.cs
            ;;
        "reverselinkedlist"|"ReverseLinkedList")
            echo "Running ReverseLinkedList solution..."
            dotnet run --no-build LinkedLists/ReverseLinkedList.cs
            ;;
        "binarysearch"|"BinarySearch")
            echo "Running BinarySearch solution..."
            dotnet run --no-build Searching/BinarySearch.cs
            ;;
        "validpalindrome"|"ValidPalindrome")
            echo "Running ValidPalindrome solution..."
            dotnet run --no-build Strings/ValidPalindrome.cs
            ;;
        "maxdepth"|"MaxDepthBinaryTree")
            echo "Running MaxDepthBinaryTree solution..."
            dotnet run --no-build Trees/MaxDepthBinaryTree.cs
            ;;
        "build")
            echo "Building project..."
            dotnet build
            ;;
        "clean")
            echo "Cleaning project..."
            dotnet clean
            ;;
        *)
            echo "Unknown solution: $1"
            echo ""
            echo "Available solutions:"
            echo "  - twosum"
            echo "  - removeduplicates"
            echo "  - climbingstairs"
            echo "  - reverselinkedlist"
            echo "  - binarysearch"
            echo "  - validpalindrome"
            echo "  - maxdepth"
            echo ""
            echo "Commands:"
            echo "  - build"
            echo "  - clean"
            ;;
    esac
fi

