using System;
using System.Collections.Generic;
using HtmlAgilityPack;
using HuflitNexus.Desktop.Domain.Models.Moodle;
using HuflitNexus.Desktop.Presentation.ViewModels;

namespace HuflitNexus.Desktop.Infrastructure.Networking
{
    public static class MoodleHtmlParser
    {
        /// <summary>
        /// Parses Moodle's raw HTML payload into a clean, bindable ParsedQuestion object.
        /// </summary>
        public static ParsedQuestion ParseQuestionHtml(string rawHtml, int slot, int questionNumber, string type)
        {
            var parsedQuestion = new ParsedQuestion
            {
                Slot = slot,
                QuestionNumber = questionNumber,
                Type = type
            };

            var doc = new HtmlDocument();
            doc.LoadHtml(rawHtml);

            // 1. Extract the main Question Text
            var qTextNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'qtext')]");
            if (qTextNode != null)
            {
                parsedQuestion.QuestionTextHtml = qTextNode.InnerHtml.Trim();
            }

            // 2. Extract Hidden Security Inputs (Sequence checks are required by Moodle to prevent data loss)
            var hiddenNodes = doc.DocumentNode.SelectNodes("//input[@type='hidden']");
            if (hiddenNodes != null)
            {
                foreach (var hidden in hiddenNodes)
                {
                    string name = hidden.GetAttributeValue("name", "");
                    string value = hidden.GetAttributeValue("value", "");
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        parsedQuestion.HiddenInputs[name] = value;
                    }
                }
            }

            // 3. Extract the Options (Currently targeting Multi-choice Radio/Checkboxes)
            // We look inside the "answer" div for inputs
            var inputNodes = doc.DocumentNode.SelectNodes("//div[@class='answer']//input[@type='radio' or @type='checkbox']");            if (inputNodes != null)
            {
                foreach (var input in inputNodes)
                {
                    string value = input.GetAttributeValue("value", "");
                    
                    // Moodle always includes a hidden "Clear my choice" radio button with value "-1". We ignore it.
                    if (value == "-1") continue;

                    var option = new ParsedOption
                    {
                        InputName = input.GetAttributeValue("name", ""),
                        Value = value,
                        IsChecked = input.Attributes.Contains("checked")
                    };

                    // Traverse the DOM to find the label text based on HUFLIT's theme structure
                    string ariaLabelId = input.GetAttributeValue("aria-labelledby", "");
                    if (!string.IsNullOrWhiteSpace(ariaLabelId))
                    {
                        // Look for the specific div containing the text
                        var labelNode = doc.DocumentNode.SelectSingleNode($"//*[@id='{ariaLabelId}']//div[contains(@class, 'flex-fill')]");
                        
                        if (labelNode != null)
                        {
                            option.LabelHtml = labelNode.InnerHtml.Trim();
                        }
                        else
                        {
                            // Fallback just in case the theme changes slightly
                            var fallbackNode = doc.DocumentNode.SelectSingleNode($"//*[@id='{ariaLabelId}']");
                            option.LabelHtml = fallbackNode?.InnerText.Trim() ?? "Option";
                        }
                    }
                    
                    option.ParentQuestion = parsedQuestion;
                    parsedQuestion.Options.Add(option);
                }
            }

            return parsedQuestion;
        }
    }
}