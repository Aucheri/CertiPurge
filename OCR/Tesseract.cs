namespace CertiPurge.OCR;

class Readers
{
	public static string GetContentFromWordString(string input)
	{
		var seperated = input.Split(' ');

		if (seperated.Length < 7)
		{
			return "";
		}

		string content = string.Join(" ", seperated[6..]);

		if (!content.StartsWith('#'))
		{
			return "";
		}

		content = content[1..];
		return content;
	}
	public static void ReadAQA(string text, out string name, out string course, out string grade, out string centrenum, out string candidate, out string awardingdate)
	{
		name = string.Empty;
		course = string.Empty;
		grade = string.Empty;
		centrenum = string.Empty;
		candidate = string.Empty;
		awardingdate = string.Empty;

		string previousLine = string.Empty;

		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}

		foreach (var line in text.Split("\n"))
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}


			var content = GetContentFromWordString(line);

			if (string.IsNullOrWhiteSpace(content))
			{
				continue;
			}

			if (previousLine.Contains("certify that") && string.IsNullOrWhiteSpace(name))
			{
				var parts = content.Split("date of birth");

				name = parts[0].Trim();
			}
			else if (previousLine.Contains("Subject") && string.IsNullOrWhiteSpace(course))
			{
				if (content.Contains("GRADE"))
				{
					var split = content.Split("GRADE");
					course = split[0].Trim();
					grade = string.Join(" ", split[1..]).Trim();
				}
				else
				{
					course = content;
				}
			}
			else if (content.Contains("GRADE") && string.IsNullOrWhiteSpace(grade))
			{
				grade = string.Join(" ", content.Split(" ")[1..]).Trim();
			}
			else if (content.Contains("CENTRE No.") && string.IsNullOrWhiteSpace(centrenum))
			{
				content = content.Replace("CENTRE No./CANDIDATE No.", "").Trim();

				var parts = content.Split(' ');

				var focus = parts[0].Trim().Split('/');
				centrenum = focus[0].Trim();
				candidate = string.Join("/", focus[1..]).Trim();

				if (candidate.EndsWith("/"))
				{
					candidate = candidate[0..^1];
				}
			}
			else if (content.Contains("examination held in"))
			{
				var parts = content.Split(' ').ToList();
				for (int i = 0; i < parts.Count(); i++)
				{
					if (string.IsNullOrWhiteSpace(parts[i]))
					{
						parts.Remove(parts[i]);
					}
				}
				awardingdate = (parts[parts.Count-2] + " " + parts[parts.Count-1]).Trim();
			}

			previousLine = content;
		}
	}

	public static void ReadBTEC(string text, out string name, out string course, out string grade, out string centrenum, out string candidate, out string awardingdate)
	{
		name = string.Empty;
		course = string.Empty;
		grade = string.Empty;
		centrenum = string.Empty;
		candidate = string.Empty;
		awardingdate = string.Empty;

		string previousLine = string.Empty;

		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}

		foreach (var line in text.Split("\n"))
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}


			var content = GetContentFromWordString(line);

			if (string.IsNullOrWhiteSpace(content))
			{
				continue;
			}

			if (previousLine.Contains("awarded to") && string.IsNullOrWhiteSpace(name))
			{
				var parts = content.Split("date of birth");

				name = parts[0].Trim();

				Console.WriteLine($"Extracted name: {name}");
			}
			else if (previousLine.Contains("Diploma") && string.IsNullOrWhiteSpace(course))
			{
				course = content[3..].Trim();
			}
			else if (content.Contains("GRADE") && string.IsNullOrWhiteSpace(grade))
			{
				grade = string.Join("", content.Split("GRADE")[1..]).Trim();
			}
			else if (previousLine.Contains("MORE THAN ONE PAGE") && string.IsNullOrWhiteSpace(centrenum))
			{
				var parts = content.Split(' ');

				centrenum = parts[0].Trim();
				candidate = parts[2].Split(":")[0].Trim();
			}
			else if (content.Contains("AWARDED :"))
			{
				var parts = content.Split(' ').ToList();
				for (int i = 0; i < parts.Count(); i++)
				{
					if (string.IsNullOrWhiteSpace(parts[i]))
					{
						parts.Remove(parts[i]);
					}
				}
				awardingdate = (parts[parts.Count-2] + " " + parts[parts.Count-1]).Trim();
			}

			previousLine = content;
		}
	}

	public static void ReadEDUQAS(string text, out string name, out string course, out string grade, out string centrenum, out string candidate, out string awardingdate)
	{
		name = string.Empty;
		course = string.Empty;
		grade = string.Empty;
		centrenum = string.Empty;
		candidate = string.Empty;
		awardingdate = string.Empty;

		string previousLine = string.Empty;

		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}

		foreach (var line in text.Split("\n"))
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}


			var content = GetContentFromWordString(line);

			if (string.IsNullOrWhiteSpace(content))
			{
				continue;
			}

			Console.WriteLine(content);

			if (line.Contains("certify that") && string.IsNullOrWhiteSpace(name))
			{
				var parts = content.Split("certify that");

				name = parts[1].Trim();

				Console.WriteLine($"Extracted name: {name}");
			}
			else if (previousLine.Contains("LEVEL:") && string.IsNullOrWhiteSpace(course))
			{
				Console.WriteLine("Split content: {");
				foreach (string word in content.Split("  "))
                {
                    //Console.WriteLine(word);
                }
				Console.WriteLine("} End");
				course = content.Split("  ")[0].Trim();

				grade = content.Split(' ')[1].Trim();
			}

			else if (content.Contains("Examination"))
			{
				var parts = content.Split(' ').ToList();
				for (int i = 0; i < parts.Count(); i++)
				{
					if (string.IsNullOrWhiteSpace(parts[i]))
					{
						parts.Remove(parts[i]);
					}
				}
				awardingdate = (parts[parts.Count-3] + " " + parts[parts.Count-1]).Trim();
			}
			foreach (string word in content.Split(' '))
            {
                if ((word.Length == 5 || word.Length == 7) && char.IsNumber(word[0]))
                {
					bool allNumbers = true;
                    foreach (char letter in word)
                    {
						if (!char.IsNumber(letter))
                        {
                            allNumbers = false;
							break;
                        }
                    }
					if (allNumbers == true)
					{
						if (word.Length == 5)
						{
							centrenum = word;
						}
						if (word.Length == 7)
						{
							candidate = word; //Add check to see if centre num has been found first
						}
					}
                }
            }

			previousLine = content;
		}
	}
	
	public static void ReadOCR(string text, out string name, out string course, out string grade, out string centrenum, out string candidate, out string awardingdate)
	{
		name = string.Empty;
		course = string.Empty;
		grade = string.Empty;
		centrenum = string.Empty;
		candidate = string.Empty;
		awardingdate = string.Empty;

		string previousLine = string.Empty;
		bool nameOnNext = false;

		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}

		foreach (var line in text.Split("\n"))
		{
			Console.WriteLine(line);

			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}


			var content = GetContentFromWordString(line);

			if (string.IsNullOrWhiteSpace(content))
			{
				continue;
			}

			if (previousLine.Contains("subject(s) shown"))
			{
				var parts = content.Split(' ').ToList();
				for (int i = 0; i < parts.Count(); i++)
				{
					if (string.IsNullOrWhiteSpace(parts[i]))
					{
						parts.Remove(parts[i]);
					}
				}
				awardingdate = (parts[parts.Count-2] + " " + parts[parts.Count-1]).Trim();
			}

			if (previousLine.Contains("subject(s) shown") && string.IsNullOrWhiteSpace(name))
			{
				nameOnNext = true;
			}
			else if (nameOnNext)
			{
				nameOnNext = false;
				name = content.Trim();
			}
			else if (previousLine.Contains("ADVANCED GCE") && string.IsNullOrWhiteSpace(course))
			{
				var split = content.Split(" ");

				Console.WriteLine(split);
				Console.WriteLine(string.Join("", split.Take(split.Length - 2)));

				course = string.Join("", split.Take(split.Length - 2)).Trim();

				grade = split[^1].Trim();
			}
			else if (line.Contains("Candidate Number:"))
			{
				var centreCan = content.Split(" ")[2].Trim();

				Console.WriteLine(centreCan);
				
				centrenum = centreCan.Split("/")[0].Trim();
				candidate = centreCan.Split("/")[1].Trim();
			}

			previousLine = content;
		}
	}
}