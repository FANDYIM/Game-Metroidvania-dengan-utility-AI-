import zipfile, xml.etree.ElementTree as ET

docx_path = r'C:\Users\LENOVO\Documents\Kuliah\Final Stage\The\Skripsi v6.docx'
with zipfile.ZipFile(docx_path) as z:
    xml_content = z.read('word/document.xml')
    rels_content = z.read('word/_rels/document.xml.rels')

root_rels = ET.fromstring(rels_content)
rel_map = {elem.attrib.get('Id'): elem.attrib.get('Target') for elem in root_rels if elem.attrib.get('Id') and elem.attrib.get('Target')}

root = ET.fromstring(xml_content)
namespaces = {
    'w': 'http://schemas.openxmlformats.org/wordprocessingml/2006/main',
    'a': 'http://schemas.openxmlformats.org/drawingml/2006/main',
    'r': 'http://schemas.openxmlformats.org/officeDocument/2006/relationships'
}

paras = root.findall('.//w:p', namespaces)
for idx in range(300, 350):
    if idx < len(paras):
        p = paras[idx]
        text = ''.join([t.text for t in p.findall('.//w:t', namespaces) if t.text])
        blips = p.findall('.//a:blip', namespaces)
        img_names = [rel_map.get(b.attrib.get('{http://schemas.openxmlformats.org/officeDocument/2006/relationships}embed'), 'N/A') for b in blips]
        if text or img_names:
            print(f'P{idx:03d}: text="{text}" | images={img_names}')
