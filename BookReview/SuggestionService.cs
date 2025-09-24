using BookReview;
using System.Collections.Generic;
using System.Web;

public static class SuggestionService
{
    private const string SessionKey = "BookLite_Suggestions";

    public static List<Suggestion> GetUserSuggestions()
    {
        // Retrieve from session
        var suggestions = HttpContext.Current.Session[SessionKey] as List<Suggestion>;

        // If null, create new list and store it
        if (suggestions == null)
        {
            suggestions = new List<Suggestion>();
            HttpContext.Current.Session[SessionKey] = suggestions;
        }

        return suggestions;
    }

    public static void AddSuggestion(Suggestion s)
    {
        var suggestions = GetUserSuggestions();
        suggestions.Add(s);

        // Save back to session
        HttpContext.Current.Session[SessionKey] = suggestions;
    }

    public static int GetTotalSuggestions()
    {
        var suggestions = GetUserSuggestions();
        return suggestions.Count;
    }
}
