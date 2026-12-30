using System;
using System.Numerics;
using System.Numerics.Tensors;
using AiChatApplication;
using Microsoft.Extensions.AI;
using OllamaSharp;

public class EmbeddingClass
{
	public async Task EmbeddingClassMethod()
	{
        
        Processor _proc = new();
        string input1 = "";
        while(input1 != "End" && input1 != "End")
        {
            string[] suppliers = _proc.GetSuppliers();
            List <ComparisonObject> comparison = new();
            input1 = Console.ReadLine()!;
            IEmbeddingGenerator<string, Embedding<float>> generator = new OllamaApiClient(new Uri("http://localhost:11434/"), "embeddinggemma");

            foreach (string i in suppliers)
            {
                GeneratedEmbeddings<Embedding<float>> vector = await generator.GenerateAsync([input1,i]);
                float similarity = TensorPrimitives.CosineSimilarity(vector[0].Vector.Span, vector[1].Vector.Span);
                ComparisonObject comparisonObject = new();
                comparisonObject.name = i;
                comparisonObject.similarity = similarity;
                comparison.Add(comparisonObject);
            }

            List<ComparisonObject> comparedList = comparison.OrderByDescending(i=>i.similarity).ToList();

            for (int i = 0; i < comparedList.Count && i < 3; i ++)
            {
                Console.WriteLine($"Similarity Score: {comparedList[i].similarity.ToString()}, Name: {comparedList[i].name}");
            }
        }
    }

    public class ComparisonObject
    {
        public string name { get; set; }
        public float similarity { get; set; }
    }
}