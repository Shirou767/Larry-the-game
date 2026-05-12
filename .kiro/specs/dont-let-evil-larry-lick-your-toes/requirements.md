# Requirements Document

## Introduction

"Don't Let Evil Larry Lick Your Toes" là một game 3D first-person survival-horror với yếu tố cat meme và storytelling. Người chơi điều khiển James, một người vô gia cư bị ung thư phổi, phải sinh tồn qua 7 ngày trong một thế giới kỳ lạ với những con mèo thần bí. Các lựa chọn của người chơi sẽ ảnh hưởng đến cốt truyện và dẫn đến nhiều kết cục khác nhau.

Game được xây dựng trên Unity với assets 3D từ Blender, tập trung vào trải nghiệm single-player offline với tone hài hước absurd nhưng có chiều sâu cảm xúc.

## Glossary

- **Game_System**: Hệ thống tổng thể quản lý game loop, state transitions, và coordination giữa các subsystems
- **Survival_System**: Hệ thống quản lý 4 thanh trạng thái sinh tồn (Hunger, Thirst, Sanity, Temperature)
- **Economy_System**: Hệ thống quản lý tiền tệ, giao dịch mua bán, và inventory
- **Time_System**: Hệ thống quản lý chu kỳ ngày/đêm và thời gian trong game
- **Narrative_System**: Hệ thống quản lý cốt truyện, dialogue, choices, và branching paths
- **Event_System**: Hệ thống quản lý hidden events, triggers, và collectibles
- **Dream_System**: Hệ thống quản lý dream sequences và mini-games
- **UI_System**: Hệ thống hiển thị giao diện người dùng
- **Player_Controller**: Component điều khiển movement và interactions của player
- **Save_System**: Hệ thống lưu và load game state
- **Audio_System**: Hệ thống quản lý âm thanh và nhạc nền
- **Cat_Entity**: Các nhân vật mèo trong game (Miguel, Ghost, Nathan, Vest_Cat, Evil_Larry)
- **Shop_Entity**: Các cửa hàng trong game world
- **Game_State**: Trạng thái tổng thể của game bao gồm player stats, inventory, story progress, time, và flags
- **Card_Collectible**: Thẻ mèo đặc biệt cần thu thập để mở True Ending
- **Status_Bar**: Thanh hiển thị các chỉ số sinh tồn
- **Mini_Map**: Bản đồ nhỏ hiển thị vị trí player và landmarks
- **Clock_Tower**: Vật thể trong game world hiển thị thời gian hiện tại

## Requirements

### Requirement 1: Survival Status Management

**User Story:** Là một người chơi, tôi muốn quản lý các chỉ số sinh tồn của nhân vật, để tôi có thể đưa ra quyết định chiến lược về việc sử dụng tài nguyên và tránh chết.

#### Acceptance Criteria

1. THE Survival_System SHALL maintain four status bars: Hunger, Thirst, Sanity, and Temperature
2. WHEN game time progresses, THE Survival_System SHALL decrease Hunger at 5% per in-game hour
3. WHEN game time progresses, THE Survival_System SHALL decrease Thirst at 7% per in-game hour
4. WHEN game time progresses, THE Survival_System SHALL decrease Sanity at 3% per in-game hour
5. WHERE Temperature system is active, WHEN game time progresses, THE Survival_System SHALL decrease Temperature at 4% per in-game hour
6. WHEN Hunger reaches 0%, THE Game_System SHALL trigger player death by starvation
7. WHEN Thirst reaches 0%, THE Game_System SHALL trigger player death by dehydration
8. WHEN Temperature reaches 0%, THE Game_System SHALL trigger player death by freezing
9. WHILE Sanity is below 30%, THE Player_Controller SHALL reduce movement speed by 40%
10. WHILE Sanity is below 30%, THE UI_System SHALL apply visual blur effect to camera
11. WHILE Sanity is below 15%, THE Game_System SHALL trigger random hallucination events
12. WHILE Sanity is below 15%, THE Game_System SHALL trigger random jump scare events
13. WHILE Temperature is below 50%, THE UI_System SHALL display breath smoke particle effect
14. WHERE Temperature system is active, THE Survival_System SHALL activate Temperature status bar on Day 5 or later
15. WHEN player consumes food item, THE Survival_System SHALL increase Hunger by the item's hunger_value
16. WHEN player consumes drink item, THE Survival_System SHALL increase Thirst by the item's thirst_value
17. FOR ALL status bars, THE Survival_System SHALL clamp values between 0% and 100%

### Requirement 2: Economy and Trading System

**User Story:** Là một người chơi, tôi muốn kiếm tiền và mua vật phẩm từ các cửa hàng, để tôi có thể duy trì sinh tồn và tiến triển trong game.

#### Acceptance Criteria

1. THE Economy_System SHALL maintain a currency balance for the player
2. WHEN player performs begging action, THE Economy_System SHALL increase currency by a random amount between 5 and 20 per successful beg
3. THE Game_System SHALL instantiate seven shop types: Bakery, Bigger_Bakery, Pharmacy, Jewelry, Grocery, Clothing_Store, and Thrift_Shop
4. WHEN player interacts with Shop_Entity, THE UI_System SHALL display shop inventory with item names and prices
5. WHEN player selects item and has sufficient currency, THE Economy_System SHALL decrease currency by item price and add item to player inventory
6. WHEN player selects item and has insufficient currency, THE UI_System SHALL display "insufficient funds" message
7. THE Economy_System SHALL prevent currency balance from becoming negative
8. WHEN player purchases consumable item, THE Economy_System SHALL add item to consumable inventory
9. WHEN player purchases quest item, THE Economy_System SHALL add item to quest inventory
10. THE Economy_System SHALL persist currency balance in Game_State

### Requirement 3: Time Progression System

**User Story:** Là một người chơi, tôi muốn thấy thời gian trôi qua trong game, để tôi có thể lên kế hoạch hoạt động và hiểu được tiến trình của câu chuyện.

#### Acceptance Criteria

1. THE Time_System SHALL maintain current in-game time with hour and minute precision
2. THE Time_System SHALL maintain current day number from 1 to 7
3. WHEN game starts, THE Time_System SHALL initialize time to Day 1, 07:00
4. THE Time_System SHALL advance in-game time at a rate of 1 in-game minute per 2 real-time seconds
5. WHEN in-game time reaches 21:00, THE Time_System SHALL trigger sleep sequence
6. WHEN sleep sequence completes, THE Time_System SHALL increment day number and reset time to 07:00
7. WHEN day number reaches 8, THE Game_System SHALL trigger ending sequence
8. WHEN player interacts with Clock_Tower, THE UI_System SHALL display current in-game time
9. THE Time_System SHALL broadcast time change events to all subscribed systems
10. THE Time_System SHALL persist current time and day in Game_State

### Requirement 4: Choice-Based Narrative System

**User Story:** Là một người chơi, tôi muốn đưa ra các lựa chọn có ý nghĩa trong câu chuyện, để tôi có thể ảnh hưởng đến cốt truyện và trải nghiệm các kết cục khác nhau.

#### Acceptance Criteria

1. THE Narrative_System SHALL maintain a story state graph with nodes and branching edges
2. WHEN player encounters Cat_Entity for the first time, THE Narrative_System SHALL present choice: "Pet" or "Chase Away"
3. WHEN player selects "Pet" choice for Miguel on Day 1, THE Narrative_System SHALL set story_flag "miguel_befriended" to true
4. WHEN player selects "Chase Away" choice for Miguel on Day 1, THE Narrative_System SHALL set story_flag "miguel_rejected" to true
5. WHILE story_flag "miguel_befriended" is true, WHEN Day 2 begins, THE Narrative_System SHALL trigger "Ghost_Route" story branch
6. WHILE story_flag "miguel_rejected" is true, WHEN Day 2 begins, THE Narrative_System SHALL trigger "Evil_Larry_Route" story branch
7. WHEN Cat_Entity makes request, THE Narrative_System SHALL present choice: "Accept" or "Refuse"
8. THE Narrative_System SHALL record all player choices in Game_State
9. WHEN ending conditions are met, THE Narrative_System SHALL select ending based on story_flags and collected_cards count
10. THE Narrative_System SHALL persist story_flags and current_story_node in Game_State

### Requirement 5: Hidden Events and Card Collection System

**User Story:** Là một người chơi, tôi muốn khám phá các sự kiện ẩn và thu thập thẻ mèo, để tôi có thể mở khóa True Ending và trải nghiệm nội dung bổ sung.

#### Acceptance Criteria

1. THE Event_System SHALL manage three Card_Collectible objects: Nathan_Card, Miguel_Card, and Vest_Cat_Card
2. WHEN player has radio item in inventory AND UIA_song is playing, WHEN player interacts with Nathan, THE Event_System SHALL award Nathan_Card
3. WHEN player has petted Miguel AND given food to Miguel, WHEN player interacts with Miguel, THE Event_System SHALL award Miguel_Card
4. WHEN player has given cigarette to Vest_Cat AND lit cigarette, WHEN player interacts with Vest_Cat, THE Event_System SHALL award Vest_Cat_Card
5. WHEN player receives Card_Collectible, THE Event_System SHALL add card to collected_cards list
6. THE Event_System SHALL prevent duplicate cards from being added to collected_cards list
7. WHEN ending sequence triggers, IF collected_cards count equals 3, THEN THE Narrative_System SHALL unlock True_Ending path
8. WHEN ending sequence triggers, IF collected_cards count is less than 3, THEN THE Narrative_System SHALL restrict to standard endings only
9. THE Event_System SHALL persist collected_cards list in Game_State

### Requirement 6: Dream Sequence System

**User Story:** Là một người chơi, tôi muốn trải nghiệm các dream sequences với mini-games, để tôi có thể tương tác với các nhân vật đặc biệt và tăng thêm sự đa dạng cho gameplay.

#### Acceptance Criteria

1. THE Dream_System SHALL manage three dream sequence types: Miguel_Walk, Ghost_Hide_Seek, and Evil_Larry_Chase
2. WHEN sleep sequence triggers on specific story nodes, THE Dream_System SHALL initiate corresponding dream sequence
3. WHILE Miguel_Walk dream is active, THE Dream_System SHALL enable guided tour mode where Miguel leads player through map
4. WHILE Ghost_Hide_Seek dream is active, THE Dream_System SHALL spawn Ghost at random hiding locations
5. WHILE Ghost_Hide_Seek dream is active, THE Dream_System SHALL maintain find_count and time_remaining
6. WHEN player finds Ghost during Ghost_Hide_Seek, THE Dream_System SHALL increment find_count
7. WHEN find_count reaches 8 OR time_remaining reaches 0, THE Dream_System SHALL end Ghost_Hide_Seek dream
8. WHILE Evil_Larry_Chase dream is active, THE Dream_System SHALL spawn Evil_Larry entity that pursues player
9. WHILE Evil_Larry_Chase dream is active, THE Dream_System SHALL maintain chase_time_remaining starting at 180 seconds
10. WHEN chase_time_remaining reaches 0, THE Dream_System SHALL end Evil_Larry_Chase dream with success outcome
11. WHEN Evil_Larry catches player during chase, THE Dream_System SHALL end Evil_Larry_Chase dream with failure outcome
12. WHEN dream sequence ends, THE Dream_System SHALL return player to normal game state
13. THE Dream_System SHALL persist dream completion flags in Game_State

### Requirement 7: Player Movement and Interaction System

**User Story:** Là một người chơi, tôi muốn di chuyển tự do trong game world và tương tác với các đối tượng, để tôi có thể khám phá môi trường và thực hiện các hành động cần thiết.

#### Acceptance Criteria

1. THE Player_Controller SHALL enable first-person camera control with mouse input
2. THE Player_Controller SHALL enable movement with WASD or arrow keys
3. THE Player_Controller SHALL set base movement speed to 5 units per second
4. WHEN player presses jump key, THE Player_Controller SHALL apply upward velocity if player is grounded
5. WHEN player aims at interactable object within 3 units, THE UI_System SHALL display interaction prompt
6. WHEN player presses interaction key while prompt is visible, THE Player_Controller SHALL trigger interaction event on target object
7. THE Player_Controller SHALL apply movement speed modifiers from Survival_System sanity effects
8. THE Player_Controller SHALL prevent movement during dialogue sequences
9. THE Player_Controller SHALL prevent movement during dream sequence transitions
10. THE Player_Controller SHALL enable collision detection with environment geometry

### Requirement 8: User Interface and HUD System

**User Story:** Là một người chơi, tôi muốn thấy thông tin quan trọng về trạng thái nhân vật và môi trường trên màn hình, để tôi có thể đưa ra quyết định sáng suốt.

#### Acceptance Criteria

1. THE UI_System SHALL display four Status_Bar elements for Hunger, Thirst, Sanity, and Temperature
2. WHEN Survival_System updates status values, THE UI_System SHALL update corresponding Status_Bar visual fill percentage within 0.1 seconds
3. THE UI_System SHALL display Mini_Map in top-right corner of screen
4. WHEN Player_Controller position changes, THE UI_System SHALL update player marker position on Mini_Map
5. WHEN player enters named location, THE UI_System SHALL display location name text for 3 seconds
6. THE UI_System SHALL display current currency amount in top-left corner
7. WHEN Economy_System updates currency, THE UI_System SHALL update currency display within 0.1 seconds
8. WHEN dialogue sequence is active, THE UI_System SHALL display dialogue box with speaker name and text
9. WHEN choice is presented, THE UI_System SHALL display choice buttons with hover and selection states
10. WHERE Temperature system is active, THE UI_System SHALL display Temperature Status_Bar
11. WHERE Temperature system is inactive, THE UI_System SHALL hide Temperature Status_Bar

### Requirement 9: Save and Load System

**User Story:** Là một người chơi, tôi muốn lưu tiến trình game và load lại sau, để tôi có thể tiếp tục chơi từ nơi đã dừng lại.

#### Acceptance Criteria

1. THE Save_System SHALL serialize Game_State to persistent storage
2. THE Save_System SHALL deserialize Game_State from persistent storage
3. THE Game_State SHALL include: player position, currency, inventory, status values, time, day, story_flags, collected_cards, and dream_completion_flags
4. WHEN player triggers save action, THE Save_System SHALL serialize current Game_State to save file
5. WHEN player triggers load action, THE Save_System SHALL deserialize Game_State from save file
6. WHEN load completes, THE Game_System SHALL restore all subsystems to loaded state
7. IF save file is corrupted, THEN THE Save_System SHALL log error and prevent load operation
8. THE Save_System SHALL support auto-save at the end of each day
9. WHEN auto-save triggers, THE Save_System SHALL save Game_State without interrupting gameplay
10. THE Save_System SHALL validate Game_State integrity before saving
11. THE Save_System SHALL validate Game_State integrity after loading

### Requirement 10: Audio and Music System

**User Story:** Là một người chơi, tôi muốn nghe nhạc nền và hiệu ứng âm thanh phù hợp, để tôi có thể đắm chìm vào không khí của game.

#### Acceptance Criteria

1. THE Audio_System SHALL manage background music tracks for different game states
2. THE Audio_System SHALL manage sound effects for player actions and events
3. WHEN game state changes to exploration, THE Audio_System SHALL play exploration music track
4. WHEN game state changes to dream sequence, THE Audio_System SHALL play dream music track
5. WHEN Evil_Larry_Chase is active, THE Audio_System SHALL play chase music track
6. WHEN player performs action with associated sound effect, THE Audio_System SHALL play corresponding sound effect
7. THE Audio_System SHALL support volume control for music and sound effects independently
8. WHEN player interacts with Nathan while UIA_song is playing, THE Audio_System SHALL continue playing UIA_song
9. THE Audio_System SHALL fade between music tracks over 2 seconds
10. THE Audio_System SHALL support 3D positional audio for Cat_Entity vocalizations

### Requirement 11: Game State Serialization

**User Story:** Là một developer, tôi muốn serialize và deserialize game state một cách đáng tin cậy, để hệ thống save/load hoạt động chính xác.

#### Acceptance Criteria

1. THE Save_System SHALL serialize Game_State to JSON format
2. THE Save_System SHALL deserialize Game_State from JSON format
3. FOR ALL valid Game_State objects, serializing then deserializing SHALL produce equivalent Game_State (round-trip property)
4. WHEN Game_State contains invalid data, THE Save_System SHALL return descriptive error message
5. THE Save_System SHALL validate all numeric fields are within valid ranges during deserialization
6. THE Save_System SHALL validate all required fields are present during deserialization
7. THE Save_System SHALL handle missing optional fields by using default values

### Requirement 12: Map and Navigation System

**User Story:** Là một người chơi, tôi muốn điều hướng qua game world với bản đồ và landmarks rõ ràng, để tôi có thể tìm đường đến các địa điểm quan trọng.

#### Acceptance Criteria

1. THE Game_System SHALL instantiate game world with four major zones: Park, Beach, Streets, and Shops
2. THE Game_System SHALL place seven Shop_Entity instances in Shops zone
3. THE Game_System SHALL place Clock_Tower in central location
4. WHEN player enters zone boundary, THE UI_System SHALL display zone name
5. THE Mini_Map SHALL display player position as icon
6. THE Mini_Map SHALL display Shop_Entity locations as icons
7. THE Mini_Map SHALL display Clock_Tower location as icon
8. THE Mini_Map SHALL update in real-time as player moves
9. THE Mini_Map SHALL use distinct icon colors for different entity types

### Requirement 13: Ending System

**User Story:** Là một người chơi, tôi muốn trải nghiệm kết cục phù hợp với các lựa chọn của mình, để tôi cảm thấy hành động của mình có ý nghĩa.

#### Acceptance Criteria

1. THE Narrative_System SHALL manage multiple ending types: E1_Larry_Got_You and True_Ending
2. WHEN Day 7 ends, THE Game_System SHALL trigger ending evaluation
3. WHEN ending evaluation occurs, IF story_flag "evil_larry_caught_player" is true, THEN THE Narrative_System SHALL trigger E1_Larry_Got_You ending
4. WHEN ending evaluation occurs, IF collected_cards count equals 3, THEN THE Narrative_System SHALL trigger True_Ending
5. WHEN ending evaluation occurs, IF no specific ending conditions are met, THEN THE Narrative_System SHALL trigger default ending
6. WHEN ending sequence plays, THE UI_System SHALL display ending cinematics
7. WHEN ending sequence completes, THE Game_System SHALL display credits
8. WHEN credits complete, THE Game_System SHALL return to main menu

### Requirement 14: Cat Entity Behavior System

**User Story:** Là một người chơi, tôi muốn tương tác với các con mèo có tính cách riêng biệt, để tôi có thể trải nghiệm các storylines độc đáo.

#### Acceptance Criteria

1. THE Game_System SHALL instantiate five Cat_Entity types: Miguel, Ghost, Nathan, Vest_Cat, and Evil_Larry
2. WHEN player approaches Cat_Entity within 2 units, THE Cat_Entity SHALL play idle animation
3. WHEN player interacts with Cat_Entity, THE Narrative_System SHALL trigger cat-specific dialogue
4. WHILE Miguel is befriended, THE Cat_Entity SHALL spawn at random locations each day
5. WHILE Ghost_Hide_Seek dream is active, THE Ghost entity SHALL hide at designated hiding spots
6. WHILE Evil_Larry_Chase is active, THE Evil_Larry entity SHALL pursue player using pathfinding
7. WHEN Evil_Larry catches player, THE Evil_Larry entity SHALL trigger catch animation and event
8. THE Cat_Entity SHALL play vocalization sound effects when interacted with
9. THE Cat_Entity SHALL persist interaction history in Game_State

### Requirement 15: Inventory Management System

**User Story:** Là một người chơi, tôi muốn quản lý các vật phẩm đã mua và sử dụng chúng khi cần, để tôi có thể tối ưu hóa sinh tồn.

#### Acceptance Criteria

1. THE Economy_System SHALL maintain inventory as list of items
2. WHEN player acquires item, THE Economy_System SHALL add item to inventory
3. WHEN player opens inventory UI, THE UI_System SHALL display all items with icons and names
4. WHEN player selects consumable item from inventory, THE Economy_System SHALL remove item from inventory and apply item effects
5. WHEN player selects quest item from inventory, THE UI_System SHALL display item description
6. THE Economy_System SHALL prevent duplicate quest items in inventory
7. THE Economy_System SHALL allow multiple consumable items of same type
8. WHEN inventory is full, THE Economy_System SHALL prevent adding new items
9. THE Economy_System SHALL set maximum inventory capacity to 20 items
10. THE Economy_System SHALL persist inventory in Game_State

### Requirement 16: Visual Effects System

**User Story:** Là một người chơi, tôi muốn thấy các hiệu ứng hình ảnh phản ánh trạng thái nhân vật, để tôi có thể hiểu rõ hơn về tình huống hiện tại.

#### Acceptance Criteria

1. WHILE Sanity is below 30%, THE UI_System SHALL apply gaussian blur post-processing effect with intensity proportional to sanity deficit
2. WHILE Temperature is below 50%, THE UI_System SHALL render breath smoke particle system at player mouth position
3. WHEN hallucination event triggers, THE UI_System SHALL display random distortion effects for 2 seconds
4. WHEN jump scare event triggers, THE UI_System SHALL display scare image and play scare sound
5. WHEN player is in dream sequence, THE UI_System SHALL apply color grading to indicate dream state
6. WHEN player dies, THE UI_System SHALL fade screen to black over 2 seconds
7. THE UI_System SHALL render all visual effects at consistent frame rate

### Requirement 17: Tutorial System

**User Story:** Là một người chơi mới, tôi muốn học cách chơi game thông qua hướng dẫn rõ ràng, để tôi có thể hiểu các mechanics cơ bản.

#### Acceptance Criteria

1. WHEN game starts on Day 1, THE Game_System SHALL activate tutorial mode
2. WHILE tutorial mode is active, THE UI_System SHALL display tutorial prompts for each core mechanic
3. WHEN player performs prompted action, THE Game_System SHALL mark tutorial step as complete
4. WHEN all tutorial steps are complete, THE Game_System SHALL deactivate tutorial mode
5. THE Game_System SHALL display tutorial for: movement, interaction, status bars, begging, shopping, and time system
6. THE Game_System SHALL prevent tutorial prompts from blocking critical UI elements
7. THE Game_System SHALL allow player to skip tutorial
8. WHEN player skips tutorial, THE Game_System SHALL immediately deactivate tutorial mode

---

## Technical Notes

### Property-Based Testing Recommendations

1. **Survival_System Status Clamping**: Test that status values remain in [0, 100] range after any sequence of operations
2. **Economy_System Non-Negative Currency**: Test that currency never becomes negative after any sequence of purchases and begging
3. **Time_System Monotonic Progression**: Test that time always moves forward and day increments correctly
4. **Save_System Round-Trip**: Test that serialize → deserialize produces equivalent Game_State for all valid states
5. **Narrative_System State Consistency**: Test that story_flags remain consistent after any sequence of choices
6. **Inventory_System Capacity**: Test that inventory never exceeds maximum capacity after any sequence of add operations

### Integration Testing Recommendations

1. **Shop Interaction Flow**: Test complete flow of entering shop, viewing items, purchasing, and inventory update
2. **Dream Sequence Transitions**: Test transitions into and out of dream sequences preserve game state correctly
3. **Ending Triggers**: Test that correct endings trigger based on specific combinations of flags and collectibles
4. **Audio Transitions**: Test that music fades correctly between game states

### Performance Considerations

- Mini_Map updates should be throttled to 10 Hz to reduce rendering overhead
- Pathfinding for Evil_Larry should use A* with maximum 100 nodes per frame
- Save operations should be asynchronous to prevent frame drops
- Status bar updates should use object pooling for UI elements
