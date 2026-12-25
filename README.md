# PixelLineRenderer

PixelLineRenderer는 여러 Transform의 위치를 연결하여 픽셀 단위의 라인을 생성하고 렌더링하는 컴포넌트입니다. 각 Transform의 월드 위치를 로컬 좌표로 변환한 뒤 픽셀 좌표로 계산하며, Bresenham 알고리즘을 사용해 두 점 사이의 라인을 그립니다.


<br>
<br>
<br>


## Usage

`SpriteRenderer`가 있는 오브젝트에 함께 붙여서 사용하며, 라인을 연결할 `Transform`들을 순서대로 배열에 등록합니다.

```csharp
[SerializeField] private Transform[] _points;
```
<img width="260" height="204" alt="image" src="https://github.com/user-attachments/assets/cb9421be-fa2d-4d0e-8d8d-4b830826a3da" />

<img width="530" height="359" alt="PixelLine" src="https://github.com/user-attachments/assets/118d1c6c-11c2-4974-afec-46a6821fe51c" />

<br>

지정한 넓이와 PPU에 맞춰 `Texture2D`와 `Sprite`를 생성하고, `Transform`의 위치가 변경되면 자동으로 픽셀 라인을 갱신합니다. 에디터 모드에서도 동작합니다.

라인은 오브젝트 위치를 중심으로 한 `width` x `height` 픽셀 영역 안에만 그려집니다.


<br>
<br>
<br>


## API

### PixelLineRenderer

**`SetPoint(Transform point, int index)`** : 지정한 인덱스의 Transform을 교체합니다. 범위를 벗어난 인덱스는 무시합니다. <br>
**`points`** : 라인을 연결할 Transform 배열. 배열 순서대로 연결하며, 비어 있는 항목은 건너뜁니다. <br>
**`color`** : 라인 색상. <br>
**`width`** : 생성할 텍스처의 가로 픽셀 수. <br>
**`height`** : 생성할 텍스처의 세로 픽셀 수. <br>
**`pixelsPerUnit`** : 월드 1유닛에 대응하는 픽셀 수. <br>
