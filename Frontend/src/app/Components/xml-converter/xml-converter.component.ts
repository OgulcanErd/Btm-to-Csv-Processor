import { Component } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';

@Component({
  selector: 'app-xml-converter',
  templateUrl: './xml-converter.component.html',
  styleUrls: ['./xml-converter.component.css']
})
export class XmlConverterComponent {
  selectedFile: File | null = null;
  isProcessing = false;
  successMessage = '';
  errorMessage = '';
  xmlPreview = '';

  processedData: any[] = [];
  parametersData: any[] = [];
  headerData: any[] = [];

  private readonly API_URL = 'https://localhost:44357/api/account/processXml';
  private lastCsvContent: string = '';

  constructor(private http: HttpClient) {}

  onFileSelected(event: any): void {
    const file = event.target?.files?.[0];
    if (file && (file.type === 'text/xml' || file.name.endsWith('.xml'))) {
      this.selectedFile = file;
      this.errorMessage = '';
      this.successMessage = '';
      this.clearTableData();

      // ✅ Otomatik olarak XML dosyasını işle
      this.processXml();
    } else {
      this.errorMessage = 'Lütfen geçerli bir XML dosyası seçin.';
      this.selectedFile = null;
      this.xmlPreview = '';
      this.clearTableData();
    }
  }

  processXml(): void {
    if (!this.selectedFile) {
      this.errorMessage = 'Lütfen bir XML dosyası seçin.';
      return;
    }

    this.isProcessing = true;
    this.errorMessage = '';
    this.successMessage = '';

    const reader = new FileReader();
    reader.onload = (e: any) => this.sendXmlToBackend(e.target.result);
    reader.onerror = () => {
      this.errorMessage = 'Dosya okuma hatası oluştu.';
      this.isProcessing = false;
    };
    reader.readAsText(this.selectedFile!);
  }

  private sendXmlToBackend(xmlContent: string): void {
    const headers = new HttpHeaders({
      'Content-Type': 'application/xml',
      'Accept': 'text/csv'
    });

    this.http.post(this.API_URL, xmlContent, {
      headers,
      responseType: 'text'
    }).subscribe({
      next: response => {
        const transformed = this.transformCsv(response);
        this.lastCsvContent = transformed;
        this.successMessage = 'XML başarıyla işlendi. Tablo oluşturuldu.';
        this.isProcessing = false;
      },
      error: err => {
        console.error('API Hatası:', err);
        this.errorMessage = `Hata: ${err.error || err.message}`;
        this.isProcessing = false;
      }
    });
  }

  private transformCsv(csv: string): string {
    const lines = csv.trim().split(/\r?\n/);
    const rows = lines.slice(1).map(line => {
      const [type, key, value] = line.split(',');
      return { type, key, value };
    });

    this.prepareTableData(rows);

    const paramValues = rows.filter(r => r.type === 'Parameters').map(r => r.value);
    const headerValues = rows.filter(r => r.type === 'Header').map(r => r.value);

    const groupBy = (type: string) => {
      const items = rows.filter(r => r.type === type);
      const keys = Array.from(new Set(items.map(i => i.key)));
      return items.reduce((groups: any[], curr, idx) => {
        const groupIdx = Math.floor(idx / keys.length);
        groups[groupIdx] = groups[groupIdx] || {};
        groups[groupIdx][curr.key] = curr.value;
        return groups;
      }, []);
    };

    const ibanGroups = groupBy('IbanHesap');
    const detailGroups = groupBy('Details');

    const headerArray = [...paramValues, ...headerValues].filter(v => v && v.trim() !== '');
    const headerRow = headerArray.join(',');

    const dataRows = ibanGroups.map((ibanObj, i) => {
      const det = detailGroups[i] || {};
      return [
        ibanObj['FinalAccountNo'] || 'null',
        ibanObj['DestinationIban'] || 'null',
        det['TotalCount'] || 'null',
        det['OrderDetails'] || 'null',
        det['TransferAmount'] || 'null',
        det['TotalAmount'] || 'null',
        det['RegisterId'] || 'null'
      ].join(',');
    });

    return [headerRow, ...dataRows].join('\r\n');
  }

  private prepareTableData(rows: any[]): void {
    this.parametersData = rows
      .filter(r => r.type === 'Parameters')
      .map(r => ({ key: r.key, value: r.value }));

    this.headerData = rows
      .filter(r => r.type === 'Header')
      .map(r => ({ key: r.key, value: r.value }));

    const groupBy = (type: string) => {
      const items = rows.filter(r => r.type === type);
      const keys = Array.from(new Set(items.map(i => i.key)));
      return items.reduce((groups: any[], curr, idx) => {
        const groupIdx = Math.floor(idx / keys.length);
        groups[groupIdx] = groups[groupIdx] || {};
        groups[groupIdx][curr.key] = curr.value;
        return groups;
      }, []);
    };

    const ibanGroups = groupBy('IbanHesap');
    const detailGroups = groupBy('Details');

    this.processedData = ibanGroups.map((ibanObj, i) => {
      const det = detailGroups[i] || {};
      return {
        DestinationIban: ibanObj['DestinationIban'] || '',
        FinalAccountNo: ibanObj['FinalAccountNo'] || '',
        TotalCount: det['TotalCount'] || '',
        OrderDetails: det['OrderDetails'] || '',
        TransferAmount: det['TransferAmount'] || '',
        TotalAmount: det['TotalAmount'] || '',
        RegisterId: det['RegisterId'] || ''
      };
    });
  }

  private clearTableData(): void {
    this.processedData = [];
    this.parametersData = [];
    this.headerData = [];
  }

  manualDownload(): void {
    if (!this.lastCsvContent) {
      this.errorMessage = 'İndirilecek veri bulunamadı.';
      return;
    }
    this.downloadCsv(this.lastCsvContent);
    this.successMessage = 'CSV başarıyla indirildi.';
  }

  private downloadCsv(content: string): void {
    const blob = new Blob([content], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = 'processed-CSV.csv';
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }

  formatFileSize(bytes: number): string {
    if (!bytes) return '0 Bytes';
    const k = 1024;
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return `${(bytes / Math.pow(k, i)).toFixed(2)} ${['Bytes', 'KB', 'MB', 'GB'][i]}`;
  }

  resetForm(): void {
    this.selectedFile = null;
    this.xmlPreview = '';
    this.successMessage = '';
    this.errorMessage = '';
    this.isProcessing = false;
    this.clearTableData();
    this.lastCsvContent = '';
  }
}
