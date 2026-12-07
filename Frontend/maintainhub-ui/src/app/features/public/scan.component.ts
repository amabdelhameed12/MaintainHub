import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { Html5Qrcode } from 'html5-qrcode';

@Component({
  selector: 'app-scan',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './scan.component.html',
  styleUrl: './scan.component.scss'
})
export class ScanComponent implements OnInit, OnDestroy {
  error: string | null = null;
  starting = true;

  private readonly readerId = 'qr-reader';
  private scanner: Html5Qrcode | null = null;
  private handledOnce = false;

  async ngOnInit(): Promise<void> {
    try {
      this.scanner = new Html5Qrcode(this.readerId);
      const cameras = await Html5Qrcode.getCameras();
      if (!cameras || cameras.length === 0) {
        this.error = 'No camera found on this device.';
        this.starting = false;
        return;
      }

      const cameraId = this.pickBackCamera(cameras) ?? cameras[0].id;

      await this.scanner.start(
        cameraId,
        { fps: 10, qrbox: { width: 240, height: 240 } },
        (decodedText) => this.onScanSuccess(decodedText),
        () => {
          /* ignore per-frame decode failures */
        }
      );
      this.starting = false;
    } catch (err) {
      this.starting = false;
      this.error = 'Could not access the camera. Check permissions and try again.';
    }
  }

  async ngOnDestroy(): Promise<void> {
    await this.stopScanner();
  }

  constructor(private readonly router: Router) {}

  private pickBackCamera(cameras: { id: string; label: string }[]): string | null {
    const back = cameras.find((c) => /back|rear|environment/i.test(c.label));
    return back ? back.id : null;
  }

  private async onScanSuccess(decodedText: string): Promise<void> {
    if (this.handledOnce) {
      return;
    }
    this.handledOnce = true;

    await this.stopScanner();

    const qrToken = this.extractQrToken(decodedText);
    if (qrToken) {
      this.router.navigate(['/r', qrToken]);
    } else {
      this.error = 'This QR code is not a recognized MaintainHub asset code.';
      this.handledOnce = false;
    }
  }

  private extractQrToken(text: string): string | null {
    const guidPattern = /[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}/;
    const match = text.match(guidPattern);
    return match ? match[0] : null;
  }

  private async stopScanner(): Promise<void> {
    if (this.scanner) {
      try {
        await this.scanner.stop();
        this.scanner.clear();
      } catch {
        /* scanner already stopped */
      }
    }
  }
}
