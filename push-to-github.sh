#!/bin/bash

# Script to help push C# Interview Practice to GitHub

echo "╔═══════════════════════════════════════════════════════╗"
echo "║   C# Interview Practice - GitHub Push Helper         ║"
echo "╚═══════════════════════════════════════════════════════╝"
echo ""

# Check if repository exists on GitHub
echo "📋 Checking GitHub repository status..."
echo ""

# Check current git status
cd /Users/duduma/code/csharp-interview-practice

echo "📊 Local Git Status:"
git status
echo ""

echo "🔗 Remote Configuration:"
git remote -v
echo ""

echo "═══════════════════════════════════════════════════════"
echo ""
echo "To push to GitHub, you need to:"
echo ""
echo "1️⃣  Create repository on GitHub:"
echo "   → Go to: https://github.com/new"
echo "   → Repository name: csharp-interview-practice"
echo "   → Description: C# implementations of popular LeetCode interview problems"
echo "   → Make it Public or Private (your choice)"
echo "   → DON'T initialize with README, .gitignore, or license"
echo "   → Click 'Create repository'"
echo ""
echo "2️⃣  Then push your code:"
echo "   → Run: git push -u origin main"
echo ""
echo "═══════════════════════════════════════════════════════"
echo ""

read -p "Have you created the GitHub repository? (y/n): " response

if [[ "$response" == "y" || "$response" == "Y" ]]; then
    echo ""
    echo "🚀 Pushing to GitHub..."
    git push -u origin main

    if [ $? -eq 0 ]; then
        echo ""
        echo "✅ Successfully pushed to GitHub!"
        echo ""
        echo "🎉 Your repository is now live at:"
        echo "   https://github.com/dudumrk2/csharp-interview-practice"
        echo ""
        echo "Next steps:"
        echo "  - Add topics/tags: csharp, leetcode, interview-prep, algorithms"
        echo "  - Star your repo for easy access"
        echo "  - Share with others!"
    else
        echo ""
        echo "❌ Push failed. Please check:"
        echo "  - Repository exists on GitHub"
        echo "  - You have proper permissions"
        echo "  - Your GitHub authentication is set up"
    fi
else
    echo ""
    echo "ℹ️  No problem! Create the repository first, then run this script again."
    echo ""
    echo "Quick link: https://github.com/new"
fi

