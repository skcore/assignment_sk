/*  Accepts a text input and determines whether it is a palindrome */

var input = Console.ReadLine() ?? string.Empty;

bool isPalindrome = !string.IsNullOrEmpty(input) && IsPalindrome(input);

var output = isPalindrome ? "The inputText is a palindrome." : "The inputText is not a palindrome or not a valid string";

Console.WriteLine(output);
Console.ReadLine();
bool IsPalindrome(string inputText)
{
    int left = 0;
    int right = inputText.Length - 1;

    while (left < right)
    {
        if (inputText[left] != inputText[right])
            return false;

        left++;
        right--;
    }

    return true;
}