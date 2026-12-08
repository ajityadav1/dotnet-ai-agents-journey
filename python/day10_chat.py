import os
from openai import OpenAI

client = OpenAI(
    base_url=os.environ["AZURE_OPENAI_ENDPOINT"],   # ends with /openai/v1/
    api_key=os.environ["AZURE_OPENAI_KEY"],
)

history = [{"role": "system", "content": "You are a concise assistant."}]
while (q := input("You: ").strip()):
    history.append({"role": "user", "content": q})
    reply = client.chat.completions.create(
        model=os.environ["AZURE_OPENAI_DEPLOYMENT"], messages=history)
    text = reply.choices[0].message.content
    history.append({"role": "assistant", "content": text})   # "the model has no memory"
    print("AI:", text)