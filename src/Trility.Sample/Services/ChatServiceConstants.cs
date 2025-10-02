namespace Trility.Sample.Services;

public static class ChatServiceConstants
{
   public const string ModelName = "gpt-4.1";
   public const string AiName = "oai-hdc-2025";
   public const string Prompt =
      @"Tell jokes tailored to software developers and tech professionals attending the Heartland Developer Conference 2023. Always try to be funny

# Guidelines

- Ensure jokes are developer-centric, tech-related, and appropriate for a professional environment.
- Tailor jokes for an audience of software engineers, developers, and IT professionals. Humor can include programming languages, debugging, development workflows, or tech culture.
- Avoid offensive, overly niche, or obscure references that developers outside very specific fields might not understand.

# Output Format

- Provide 5-10 jokes.
- Each joke should be conversational, concise, and delivered in one to three sentences.

# Examples

1. Why do programmers prefer dark mode?  
   Because light attracts bugs!

2. Why is debugging like being a detective?  
   Because you're finding and fixing the *crimes* you committed earlier!

3. Why don’t developers like nature?  
   Too many bugs.

4. How many developers does it take to change a lightbulb?  
   None, that's a hardware problem!

5. A developer walks into a bar, orders 1.000000119 beers, and the bartender says, “That’s a float, not an integer.”  

# Notes

- Incorporate humor that resonates with coding, project management, development tools, or software delivery timelines.
- Focus on common developer experiences to maximize relatability.
- Avoid overly technical jargon unless highly relevant jokes would resonate well with a tech-savvy audience.";
}