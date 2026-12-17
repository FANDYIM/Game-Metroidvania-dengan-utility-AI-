import zipfile, xml.etree.ElementTree as ET

docx_path = r'C:\Users\LENOVO\Documents\Kuliah\Final Stage\The\Skripsi v6.docx'
with zipfile.ZipFile(docx_path) as z:
    xml_content = z.read('word/document.xml')

root = ET.fromstring(xml_content)
namespaces = {'w': 'http://schemas.openxmlformats.org/wordprocessingml/2006/main'}

text_p = []
for p in root.findall('.//w:p', namespaces):
    texts = [node.text for node in p.findall('.//w:t', namespaces) if node.text]
    if texts:
        text_p.append(''.join(texts))

full_text = '\n'.join(text_p)

with open(r'c:\Users\LENOVO\Documents\Kuliah\Final Stage\Project Resevoir\extracted_skripsi_v3.txt', 'w', encoding='utf-8') as f:
    f.write(full_text)

print('Audit of Skripsi v6.docx:')
print('Total lines:', len(text_p))

tags_to_check = ['[masukan', '[TABEL', 'BAB 5', 'BAB V', '5.1', '5.2', '3.4', '4.4']
for tag in tags_to_check:
    matches = [line for line in text_p if tag in line]
    print(f'Tag "{tag}" count: {len(matches)}')
    for m in matches[:3]:
        print(f'  -> {m[:100]}')
